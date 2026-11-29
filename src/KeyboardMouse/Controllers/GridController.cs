using System.Drawing;
using KeyboardMouse.Config;
using KeyboardMouse.Core;
using KeyboardMouse.Input;
using KeyboardMouse.Output;
using KeyboardMouse.Overlays;

namespace KeyboardMouse.Controllers;

/// <summary>
/// Grid mode. Two styles share one controller, picked by
/// <see cref="GridSettings.Style"/> each time the grid opens.
///
/// <b>Recursive</b> (the default): a 3 x 3 grid over the monitor. Each cell key
/// moves the pointer to that cell's centre and makes the cell the next, smaller
/// 3 x 3 grid; after <see cref="GridSettings.MaxDepth"/> levels the grid closes
/// with the pointer parked there. Backspace goes up a level, Tab or the Grid key
/// closes keeping the position, Space/Enter click, N switches monitor, Esc
/// restores the original pointer.
///
/// <b>Codes</b>: one grid of small cells over the screen, and three characters
/// printed in every cell.
///
/// The three characters are the complete code that reaches the cell, so they
/// are readable before anything is typed. Typing narrows the grid: the first
/// character lights a block of cells, the second one column of that block, and
/// the third moves the pointer to the centre of the cell. When the configured
/// keys are too few for the lattice, more keys join the codes.
/// There is no second grid and no extra level to step into.
///
/// The lattice adapts to the monitor: a cell keeps roughly its size, so a bigger
/// screen is divided into more cells instead of wider ones.
///
/// Grid mode never clicks by itself: a finished code parks the pointer on the
/// cell and closes the grid, so the click is the user's own Space in mouse mode
/// (Space or Enter inside the grid still click straight away). Tab moves without
/// clicking too, the next monitor key
/// (keys.nextMonitor, N by default) switches monitors, Backspace takes a
/// character back, the grid key closes keeping the position, and Esc
/// cancels and restores the original pointer.
/// </summary>
public sealed class GridController : IModeController
{
    /// <summary>What finishing a code does with the pointer.</summary>
    private enum GridAction
    {
        Left,
        Right
    }

    private readonly IMouseOutput _mouse;
    private readonly Func<Point> _cursor;
    private readonly IGridOverlay _overlay;
    private readonly Action<Action> _dispatch;

    private IMonitorService? _monitors;
    private GridSettings _settings;
    private KeysSettings _keys;
    private PhysicalKey _gridKey = PhysicalKey.G;
    private PhysicalKey _monitorKey = PhysicalKey.N;
    private PhysicalKey[] _keyChars = [];
    private string[] _keyLabels = [];
    private PhysicalKey[] _codeKeys = [];   // the keys the codes are written with
    private string[] _codeLabels = [];
    private string[] _labels = [];
    private GridCodes.Blocks _blocks = new(1, 1);
    private PhysicalKey[] _cellKeys = [];
    private string[] _cellLabels = [];
    private PhysicalKey _recursiveMonitorKey = PhysicalKey.N;
    private readonly List<Rectangle> _parents = new();
    private bool _recursive;
    private Rectangle _rect;
    private int _depth;
    private int _columns = GridSettings.DefaultColumns;
    private int _rows = GridSettings.DefaultRows;
    private bool _active;
    private Point _savedPointer;
    private MonitorInfo? _monitor;
    private Rectangle _root;
    private string _typed = string.Empty;
    private int _highlight = -1;
    private Point _target;

    public GridController(
        IMouseOutput mouse,
        IMonitorService? monitors,
        IGridOverlay overlay,
        GridSettings settings,
        Func<Point>? cursor = null,
        Action<Action>? dispatch = null,
        KeysSettings? keys = null)
    {
        _mouse = mouse;
        _monitors = monitors;
        _overlay = overlay;
        _settings = settings;
        _keys = keys ?? new KeysSettings();
        _cursor = cursor ?? Pointer.Position;
        _dispatch = dispatch ?? (action => action());
        ParseSettings();
        ParseControlKeys();
    }

    public bool IsActive => _active;

    public void UpdateSettings(GridSettings settings)
    {
        _settings = settings;
        ParseSettings();
        ParseControlKeys();

        if (_active)
        {
            Close(restore: false);
        }
    }

    public void UpdateKeys(KeysSettings settings)
    {
        _keys = settings;
        ParseControlKeys();
        ApplyLattice(_root);
    }

    public void Open()
    {
        if (_active)
        {
            Close(restore: false);
            return;
        }

        ParseSettings();
        _monitors ??= new Monitors();

        _savedPointer = _cursor();
        _monitor = _monitors.GetAtPoint(_savedPointer);
        _root = _monitor.Bounds;
        _recursive = _settings.IsRecursive;
        ApplyLattice(_root);
        ResetSelection();
        ResetLevels();
        _active = true;
        Show();
    }

    /// <summary>Which style the open grid uses (the one it opened with).</summary>
    public bool IsRecursive => _active ? _recursive : _settings.IsRecursive;

    public HandleResult Handle(KeyEvent keyEvent, ModifierState modifiers)
    {
        if (!_active)
        {
            return HandleResult.PassThrough;
        }

        // Modifiers pass through so the final click can be Shift-modified.
        if (keyEvent.Key.IsModifier())
        {
            return HandleResult.PassThrough;
        }

        if (!keyEvent.IsDown || keyEvent.IsRepeat)
        {
            return HandleResult.Swallow;
        }

        if (keyEvent.Key == PhysicalKey.Escape)
        {
            Cancel();
            return HandleResult.Swallow;
        }

        if (_recursive)
        {
            HandleRecursive(keyEvent.Key, modifiers);
            return HandleResult.Swallow;
        }

        if (keyEvent.Key == PhysicalKey.Backspace)
        {
            RemoveLastCharacter();
            return HandleResult.Swallow;
        }

        if (keyEvent.Key == PhysicalKey.Tab)
        {
            // Tab parks the pointer on the highlighted cell without clicking.
            // Before anything is typed there is no cell to park on, so Tab only
            // keeps the grid open: switching monitor is the monitor key's job.
            if (_typed.Length > 0 && _highlight >= 0)
            {
                ParkPointer();
                Close(restore: false);
            }

            return HandleResult.Swallow;
        }

        if (_monitorKey != PhysicalKey.None && keyEvent.Key == _monitorKey)
        {
            MoveToNextMonitor();
            return HandleResult.Swallow;
        }

        // The grid key never writes a code, so it closes the grid on its own
        // (Ctrl + the grid key still works too).
        if (_gridKey != PhysicalKey.None && keyEvent.Key == _gridKey)
        {
            Close(restore: false);
            return HandleResult.Swallow;
        }

        if (keyEvent.Key == PhysicalKey.Space)
        {
            ExecuteAction(ActionFor(modifiers));
            return HandleResult.Swallow;
        }

        if (keyEvent.Key == PhysicalKey.Enter)
        {
            ExecuteAction(GridAction.Right);
            return HandleResult.Swallow;
        }

        int index = FindKey(_codeKeys, keyEvent.Key);

        if (index >= 0)
        {
            TypeCharacter(_codeLabels[index]);
        }

        return HandleResult.Swallow;
    }

    /// <summary>
    /// One key of the recursive grid. A cell key narrows the grid into that
    /// cell. A control that is also a cell key gives way to the cell, so the
    /// Grid key then needs Ctrl and the monitor key is off.
    /// </summary>
    private void HandleRecursive(PhysicalKey key, ModifierState modifiers)
    {
        switch (key)
        {
            case PhysicalKey.Backspace:
                GoUp();
                return;

            case PhysicalKey.Tab:
                Close(restore: false);
                return;

            case PhysicalKey.Space:
                ExecuteAction(ActionFor(modifiers));
                return;

            case PhysicalKey.Enter:
                ExecuteAction(GridAction.Right);
                return;
        }

        int cell = FindKey(_cellKeys, key);

        if (key == _gridKey &&
            key != PhysicalKey.None &&
            (modifiers.Ctrl || cell < 0))
        {
            Close(restore: false);
            return;
        }

        if (_recursiveMonitorKey != PhysicalKey.None && key == _recursiveMonitorKey)
        {
            MoveToNextMonitor();
            return;
        }

        if (cell >= 0)
        {
            SelectCell(cell);
        }
    }

    private void SelectCell(int index)
    {
        var cell = GridMath.SubRect(_rect, index, RecursiveSide, RecursiveSide);
        if (cell.Width < 1 || cell.Height < 1)
        {
            return;
        }

        _parents.Add(_rect);
        _rect = cell;
        _depth++;
        _target = GridMath.Center(_rect);
        ParkPointer();

        if (_depth >= MaxDepth || _rect.Width <= 2 || _rect.Height <= 2)
        {
            Close(restore: false);
            return;
        }

        Show();
    }

    private void GoUp()
    {
        if (_parents.Count == 0)
        {
            return;
        }

        _rect = _parents[^1];
        _parents.RemoveAt(_parents.Count - 1);
        _depth = Math.Max(0, _depth - 1);

        // Back at the whole monitor the pointer returns to where it started.
        _target = _parents.Count == 0 ? _savedPointer : GridMath.Center(_rect);
        ParkPointer();
        Show();
    }

    private int MaxDepth => Math.Clamp(
        _settings.MaxDepth,
        GridSettings.MinMaxDepth,
        GridSettings.MaxMaxDepth);

    /// <summary>The recursive grid is always three cells by three.</summary>
    public const int RecursiveSide = 3;

    private void ResetLevels()
    {
        _parents.Clear();
        _depth = 0;
        _rect = _root;
    }

    /// <summary>Shift turns the click into a right click; without it, a left click.</summary>
    private static GridAction ActionFor(ModifierState modifiers) =>
        modifiers.Shift ? GridAction.Right : GridAction.Left;

    /// <summary>
    /// Adds one character of a cell code. A character that no remaining cell can
    /// accept is ignored, so a stray key never moves the selection. The code
    /// that completes a cell only moves the pointer there and closes the grid;
    /// clicking is always the user's own Space.
    /// </summary>
    private void TypeCharacter(string character)
    {
        if (character.Length == 0 || _typed.Length >= GridCodes.Length)
        {
            return;
        }

        string candidate = _typed + character;
        int match = FirstMatch(candidate);

        if (match < 0)
        {
            return;
        }

        _typed = candidate;
        _highlight = match;
        _target = CenterOf(match);

        if (_typed.Length == GridCodes.Length)
        {
            // The completed code only parks the pointer and closes the grid: the
            // click belongs to the user (Space in mouse mode), so a mistyped last
            // character can never fire one.
            ParkPointer();
            Close(restore: false);
            return;
        }

        Show();
    }

    private void RemoveLastCharacter()
    {
        if (_typed.Length == 0)
        {
            return;
        }

        _typed = _typed[..^1];

        if (_typed.Length == 0)
        {
            _highlight = -1;
            _target = _savedPointer;
        }
        else
        {
            _highlight = FirstMatch(_typed);
            _target = _highlight >= 0 ? CenterOf(_highlight) : _savedPointer;
        }

        Show();
    }

    private int FirstMatch(string prefix)
    {
        for (int i = 0; i < _labels.Length; i++)
        {
            if (GridCodes.Matches(_labels[i], prefix))
            {
                return i;
            }
        }

        return -1;
    }

    private Point CenterOf(int index) =>
        GridMath.Center(GridMath.SubRect(_root, index, _columns, _rows));

    private void ParkPointer() => _mouse.MoveTo(_target.X, _target.Y);

    private void ExecuteAction(GridAction action)
    {
        _mouse.MoveTo(_target.X, _target.Y);

        switch (action)
        {
            case GridAction.Right:
                _mouse.RightClick();
                break;

            case GridAction.Left:
                _mouse.LeftClick();
                break;
        }

        Close(restore: false);
    }

    private void MoveToNextMonitor()
    {
        _monitors ??= new Monitors();
        var next = _monitors.Next(_root.Width > 0 ? GridMath.Center(_root) : _savedPointer);

        _monitor = next;
        _root = next.Bounds;
        ApplyLattice(_root);
        ResetLevels();
        _typed = string.Empty;
        _highlight = -1;
        _target = GridMath.Center(_root);

        if (_recursive)
        {
            ParkPointer();
        }

        Show();
    }

    private void Cancel() => Close(restore: true);

    private void Close(bool restore)
    {
        _overlay.Hide();
        _active = false;
        ResetSelection();
        ResetLevels();

        if (restore)
        {
            _mouse.MoveTo(_savedPointer.X, _savedPointer.Y);
        }
    }

    private void ResetSelection()
    {
        _typed = string.Empty;
        _highlight = -1;
        _target = _active ? GridMath.Center(_root) : _savedPointer;
    }

    private void Show()
    {
        if (_monitor is null)
        {
            return;
        }

        // Rendering a full-monitor bitmap inside the keyboard hook would risk
        // the low-level hook timeout, so hand it to the dispatcher.
        _dispatch(() =>
        {
            if (!_active || _monitor is null)
            {
                return;
            }

            if (_recursive)
            {
                _overlay.Show(new GridOverlayState(
                    _monitor,
                    _rect,
                    RecursiveSide,
                    RecursiveSide,
                    _cellLabels,
                    string.Empty,
                    -1,
                    _target,
                    Recursive: true,
                    Depth: _depth,
                    MaxDepth: MaxDepth));
                return;
            }

            _overlay.Show(new GridOverlayState(
                _monitor,
                _root,
                _columns,
                _rows,
                _labels,
                _typed,
                _highlight,
                _target,
                BlocksAcross: _blocks.Across,
                BlocksDown: _blocks.Down));
        });
    }

    public void Reset()
    {
        if (_active)
        {
            Close(restore: false);
        }
    }

    private static int FindKey(PhysicalKey[] keys, PhysicalKey key)
    {
        for (int i = 0; i < keys.Length; i++)
        {
            if (keys[i] == key)
            {
                return i;
            }
        }

        return -1;
    }

    private void ParseSettings()
    {
        ParseKeys(_settings.Keys, GridSettings.DefaultKeys(), out _keyChars, out _keyLabels);
        ParseKeys(
            _settings.RecursiveKeys,
            GridSettings.DefaultRecursiveKeys(),
            out _cellKeys,
            out _cellLabels);
        ApplyLattice(_root);
    }

    /// <summary>
    /// Sizes the lattice for the monitor it covers. Adapting keeps a cell about
    /// the same size on every screen, so a bigger monitor simply gets more of
    /// them; without it the configured columns and rows are used as they are.
    /// </summary>
    private void ApplyLattice(Rectangle bounds)
    {
        if (_settings.AdaptToScreen)
        {
            _columns = GridSettings.ColumnsFor(bounds.Width);
            _rows = GridSettings.RowsFor(bounds.Height);
        }
        else
        {
            _columns = Math.Clamp(_settings.Columns, GridSettings.MinColumns, GridSettings.MaxColumns);
            _rows = Math.Clamp(_settings.Rows, GridSettings.MinRows, GridSettings.MaxRows);
        }

        BuildCodeKeys(GridCodes.KeysNeeded(_columns, _rows));
        _labels = GridCodes.Build(_columns, _rows, _codeLabels);
        _blocks = GridCodes.Plan(_columns, _rows, _codeLabels.Length)!.Value;
    }

    /// <summary>
    /// Extra keys, in order, for a lattice that the configured keys cannot
    /// address in three characters: the cell count is never cut to fit.
    /// </summary>
    private static readonly PhysicalKey[] ExtraCodeKeys =
    [
        PhysicalKey.Q, PhysicalKey.W, PhysicalKey.E, PhysicalKey.R, PhysicalKey.T,
        PhysicalKey.Y, PhysicalKey.U, PhysicalKey.I, PhysicalKey.O, PhysicalKey.P,
        PhysicalKey.Z, PhysicalKey.X, PhysicalKey.C, PhysicalKey.V, PhysicalKey.B,
        PhysicalKey.M, PhysicalKey.Comma, PhysicalKey.Period, PhysicalKey.Slash,
        PhysicalKey.Apostrophe, PhysicalKey.LeftBracket, PhysicalKey.RightBracket,
        PhysicalKey.A, PhysicalKey.S, PhysicalKey.D, PhysicalKey.F, PhysicalKey.H,
        PhysicalKey.J, PhysicalKey.K, PhysicalKey.L, PhysicalKey.Semicolon,
        PhysicalKey.D1, PhysicalKey.D2, PhysicalKey.D3, PhysicalKey.D4, PhysicalKey.D5,
        PhysicalKey.D6, PhysicalKey.D7, PhysicalKey.D8, PhysicalKey.D9, PhysicalKey.D0,
    ];

    /// <summary>
    /// The configured grid keys (blank slots and the Grid key skipped),
    /// followed by as many extra keys as the lattice needs. The Grid key never
    /// writes a code, so pressing it always closes the grid; extras never take
    /// the Grid or Next monitor key either.
    /// </summary>
    private void BuildCodeKeys(int needed)
    {
        var keys = new List<PhysicalKey>();
        var labels = new List<string>();
        var grid = ResolveControl(_keys.Grid, PhysicalKey.G);
        var monitor = ResolveControl(_keys.NextMonitor, PhysicalKey.N);

        for (int i = 0; i < _keyChars.Length; i++)
        {
            if (_keyChars[i] != PhysicalKey.None && _keyChars[i] != grid)
            {
                keys.Add(_keyChars[i]);
                labels.Add(_keyLabels[i]);
            }
        }

        foreach (var extra in ExtraCodeKeys)
        {
            if (keys.Count >= needed)
            {
                break;
            }

            if (extra == grid || extra == monitor || keys.Contains(extra))
            {
                continue;
            }

            keys.Add(extra);
            labels.Add(KeyNames.Display(extra));
        }

        _codeKeys = keys.ToArray();
        _codeLabels = labels.ToArray();
    }

    private static void ParseKeys(
        IReadOnlyList<string>? names,
        string[] defaults,
        out PhysicalKey[] keys,
        out string[] labels)
    {
        var parsed = new PhysicalKey[defaults.Length];
        var text = new string[defaults.Length];
        var seen = new HashSet<PhysicalKey>();
        bool useNames = names is not null && names.Count == defaults.Length;

        for (int i = 0; i < parsed.Length; i++)
        {
            string? name = useNames ? names![i] : defaults[i];

            if (string.IsNullOrWhiteSpace(name))
            {
                // An empty slot is deliberately unselectable.
                parsed[i] = PhysicalKey.None;
                continue;
            }

            if (!KeyNames.TryParse(name, out var key) || IsReservedKey(key))
            {
                KeyNames.TryParse(defaults[i], out key);
            }

            if (key == PhysicalKey.None || IsReservedKey(key) || !seen.Add(key))
            {
                parsed[i] = PhysicalKey.None;
                continue;
            }

            parsed[i] = key;
            text[i] = KeyNames.Display(key);
        }

        keys = parsed;
        labels = text;
    }

    private void ParseControlKeys()
    {
        _gridKey = ResolveControl(_keys.Grid, PhysicalKey.G);

        // The monitor key must not be one the grid types with: a cell character
        // that also switched monitors would make those cells unreachable.
        var monitor = ResolveControl(_keys.NextMonitor, PhysicalKey.N);
        _monitorKey = Array.IndexOf(_keyChars, monitor) < 0 && !IsReservedKey(monitor)
            ? monitor
            : PhysicalKey.None;
        _recursiveMonitorKey = Array.IndexOf(_cellKeys, monitor) < 0 && !IsReservedKey(monitor)
            ? monitor
            : PhysicalKey.None;
    }

    private static PhysicalKey ResolveControl(string? name, PhysicalKey fallback)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return PhysicalKey.None;
        }

        return KeyNames.TryParse(name, out var key) &&
               key != PhysicalKey.None &&
               key != PhysicalKey.Escape &&
               !key.IsModifier()
            ? key
            : fallback;
    }

    private static bool IsReservedKey(PhysicalKey key) =>
        key is PhysicalKey.None
            or PhysicalKey.Escape
            or PhysicalKey.Backspace
            or PhysicalKey.Space
            or PhysicalKey.Enter
            or PhysicalKey.Tab
            or PhysicalKey.CapsLock ||
        key.IsModifier();
}
