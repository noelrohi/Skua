using Avalonia.Controls;

namespace Skua.Avalonia.Views;

/// <summary>
/// Ports <c>ListBoxCommonContextMenuBehavior</c>: adds "Select All" (multi-selection lists only) and "Unselect All" to a list's context menu,
/// after any items it already has. Each opening shows or hides them for the list's selection mode and turns them off when they'd do nothing.
/// </summary>
/// <remarks>WPF also adds these to the window menu for lists without their own; the Mac App's windows have no context menu, so it adds them to
/// each list instead.</remarks>
public static class ListSelectionMenu
{
    public static void Attach(ListBox list)
    {
        ContextMenu menu = list.ContextMenu ??= new ContextMenu();
        Separator separator = new();
        MenuItem selectAll = new() { Header = "Select All" };
        MenuItem unselectAll = new() { Header = "Unselect All" };
        selectAll.Click += (_, _) => list.SelectAll();
        unselectAll.Click += (_, _) => list.UnselectAll();
        bool hasItemsBefore = menu.Items.Count > 0;
        menu.Items.Add(separator);
        menu.Items.Add(selectAll);
        menu.Items.Add(unselectAll);
        // A right-click raises Opening before the menu shows; Open() in code raises Opened alone.
        menu.Opening += (_, _) => Update();
        menu.Opened += (_, _) => Update();

        void Update()
        {
            bool multi = list.SelectionMode.HasFlag(SelectionMode.Multiple);
            int selected = list.SelectedItems?.Count ?? 0;
            separator.IsVisible = hasItemsBefore;
            selectAll.IsVisible = multi;
            selectAll.IsEnabled = list.ItemCount > selected;
            unselectAll.IsEnabled = selected > 0;
        }
    }
}
