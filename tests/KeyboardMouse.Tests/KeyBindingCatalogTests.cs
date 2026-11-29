using KeyboardMouse.Config;
using KeyboardMouse.Core;

namespace KeyboardMouse.Tests;

public class KeyBindingCatalogTests
{
    [Fact]
    public void Catalog_HasFortySevenEditableBindings()
    {
        Assert.Equal(47, KeyBindingCatalog.All.Count);
        Assert.Equal(28, KeyBindingCatalog.NormalPool.Count());
        Assert.Equal(9, KeyBindingCatalog.RecursiveGridPool.Count());
        Assert.Equal(10, KeyBindingCatalog.GridPool.Count());
        Assert.Equal(KeyBindingCatalog.All.Count, KeyBindingCatalog.All.Select(b => b.Id).Distinct().Count());
    }

    [Fact]
    public void Normalize_PreservesEmptyValues()
    {
        var settings = new Settings
        {
            Activation = new ActivationSettings { ToggleKey = "" },
            Keys = new KeysSettings { Up = "" },
            Grid = new GridSettings
            {
                Keys = ["", "S", "D", "F", "G", "H", "J", "K", "L", ";"]
            }
        };

        settings.Normalize();

        Assert.Equal("", settings.Activation.ToggleKey);
        Assert.Equal("", settings.Keys.Up);
        Assert.Equal("", settings.Grid.Keys[0]);
    }

    [Fact]
    public void Normalize_CanonicalizesAndRepairsValues()
    {
        var settings = new Settings
        {
            Activation = new ActivationSettings { ToggleKey = "capslock" },
            Keys = new KeysSettings { Up = "LeftCtrl", Down = "NoSuchKey" },
            Grid = new GridSettings
            {
                Keys = ["a", "s", "d", "f", "g", "h", "j", "k", "l", ";"]
            }
        };

        settings.Normalize();

        Assert.Equal("CapsLock", settings.Activation.ToggleKey);
        Assert.Equal("I", settings.Keys.Up);
        Assert.Equal("K", settings.Keys.Down);
        Assert.Equal("A", settings.Grid.Keys[0]);
        Assert.Equal("Semicolon", settings.Grid.Keys[9]);
    }

    [Fact]
    public void Normalize_RepairsTheGridKeysAndSize()
    {
        var settings = new Settings
        {
            Grid = new GridSettings
            {
                Keys = null!,
                Columns = -3,
                Rows = 500
            }
        };

        settings.Normalize();

        Assert.Equal(10, settings.Grid.Keys.Length);
        Assert.Equal("A", settings.Grid.Keys[0]);
        Assert.Equal(GridSettings.MinColumns, settings.Grid.Columns);
        Assert.Equal(GridSettings.MaxRows, settings.Grid.Rows);
    }

    [Fact]
    public void Normalize_RepairsDuplicateGridKeys()
    {
        var settings = new Settings();
        settings.Grid.Keys[1] = "A";

        settings.Normalize();

        Assert.Equal("A", settings.Grid.Keys[0]);
        Assert.Equal("S", settings.Grid.Keys[1]);
        Assert.Equal(
            settings.Grid.Keys.Length,
            settings.Grid.Keys.Distinct().Count());
    }

    [Fact]
    public void Normalize_RemovesDuplicates()
    {
        var settings = new Settings
        {
            Keys = new KeysSettings { Up = "I", Left = "I", Down = "I" }
        };

        settings.Normalize();

        Assert.Equal("I", settings.Keys.Up);
        Assert.Equal("J", settings.Keys.Left);
        Assert.Equal("K", settings.Keys.Down);
    }

    [Fact]
    public void TryAssign_SwapsWithinNormalPool()
    {
        var settings = new Settings();
        settings.Normalize();

        Assert.True(KeyBindingCatalog.TryAssign(settings, "up", "J", out var swapped));
        Assert.Equal("J", settings.Keys.Up);
        Assert.Equal("I", settings.Keys.Left);
        Assert.Equal("left", swapped);
    }

    [Fact]
    public void TryAssign_WithoutSwap_OldActionLosesItsKey()
    {
        var settings = new Settings();
        settings.Normalize();

        Assert.True(KeyBindingCatalog.TryAssign(settings, "up", "J", out var swapped, swap: false));
        Assert.Equal("J", settings.Keys.Up);
        Assert.Equal(string.Empty, settings.Keys.Left);
        Assert.Equal("left", swapped);
    }

    [Fact]
    public void TryAssign_WithoutSwap_MouseModeKeepsAKey()
    {
        var settings = new Settings();
        settings.Normalize();

        Assert.True(KeyBindingCatalog.TryAssign(settings, "up", "CapsLock", out var swapped, swap: false));
        Assert.Equal("CapsLock", settings.Keys.Up);
        Assert.Equal("I", settings.Activation.ToggleKey);
        Assert.Equal("toggle", swapped);
    }

    [Fact]
    public void TryAssign_GridPoolIsIndependent()
    {
        var settings = new Settings();
        settings.Normalize();

        Assert.True(KeyBindingCatalog.TryAssign(settings, "grid0", "I", out var swapped));
        Assert.Equal("I", settings.Grid.Keys[0]);
        Assert.Equal("I", settings.Keys.Up);
        Assert.Null(swapped);
    }

    [Fact]
    public void TryAssign_SwapsWithinGridPool()
    {
        var settings = new Settings();
        settings.Normalize();

        Assert.True(KeyBindingCatalog.TryAssign(settings, "grid0", "S", out var swapped));
        Assert.Equal("S", settings.Grid.Keys[0]);
        Assert.Equal("A", settings.Grid.Keys[1]);
        Assert.Equal("grid1", swapped);
    }

    [Fact]
    public void TryAssign_RejectsEscapeModifiersAndGridControls()
    {
        var settings = new Settings();
        settings.Normalize();

        Assert.False(KeyBindingCatalog.TryAssign(settings, "up", "Escape", out _));
        Assert.False(KeyBindingCatalog.TryAssign(settings, "up", "LeftCtrl", out _));
        Assert.False(KeyBindingCatalog.TryAssign(settings, "up", "None", out _));

        foreach (string reserved in new[] { "Space", "Enter", "Tab", "Backspace", "CapsLock" })
        {
            Assert.False(KeyBindingCatalog.TryAssign(settings, "grid0", reserved, out _));
        }
    }

    [Fact]
    public void Unbind_And_Reset_Work()
    {
        var settings = new Settings();
        settings.Normalize();

        Assert.True(KeyBindingCatalog.Unbind(settings, "up"));
        Assert.Equal("", settings.Keys.Up);

        Assert.True(KeyBindingCatalog.Reset(settings, "up", out _));
        Assert.Equal("I", settings.Keys.Up);
    }

    [Fact]
    public void ResetAll_RestoresDefaults()
    {
        var settings = new Settings();
        settings.Normalize();
        settings.Keys.Up = "Q";
        settings.Grid.Keys[0] = "Q";

        KeyBindingCatalog.ResetAll(settings);

        Assert.Equal("I", settings.Keys.Up);
        Assert.Equal("A", settings.Grid.Keys[0]);
    }

    [Fact]
    public void HintAlphabet_NormalizesSupportedCharacters()
    {
        Assert.Equal("asdf12;", HintLabels.Normalize("A A S D F 1 2 ;"));
    }

    [Fact]
    public void HintLabels_SupportsDigits()
    {
        var labels = HintLabels.Generate(4, "ab1");
        Assert.All(labels, label => Assert.True(label.All(c => char.IsLetterOrDigit(c))));
    }
}
