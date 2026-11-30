using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Skua.Avalonia.Views;

namespace Skua.Avalonia.Tests;

/// <summary>The Select All and Unselect All items <see cref="ListSelectionMenu"/> adds to a list's context menu.</summary>
public sealed class ListSelectionMenuTests
{
    [AvaloniaFact]
    public async Task A_multi_selection_list_gets_Select_All_and_Unselect_All_after_its_own_items()
    {
        ListBox list = new() { ItemsSource = new[] { "a", "b", "c" }, SelectionMode = SelectionMode.Multiple };
        list.ContextMenu = new ContextMenu { Items = { new MenuItem { Header = "Remove All" } } };
        ListSelectionMenu.Attach(list);
        Window window = new() { Content = list };
        window.Show();
        try
        {
            ContextMenu menu = list.ContextMenu!;
            Assert.Equal(["Remove All", "Select All", "Unselect All"], menu.Items.OfType<MenuItem>().Select(i => (string)i.Header!));
            Assert.Single(menu.Items.OfType<Separator>());

            MenuItem selectAll = await OpenAsync(menu, list, "Select All");
            MenuItem unselectAll = Item(menu, "Unselect All");
            Assert.True(selectAll.IsVisible && selectAll.IsEnabled);
            Assert.False(unselectAll.IsEnabled);

            selectAll.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
            Assert.Equal(3, list.SelectedItems!.Count);
            menu.Close();

            await OpenAsync(menu, list, "Select All");
            Assert.False(selectAll.IsEnabled);
            Assert.True(unselectAll.IsEnabled);
            unselectAll.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
            Assert.Empty(list.SelectedItems!);
            menu.Close();
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public async Task A_single_selection_list_offers_Unselect_All_alone()
    {
        ListBox list = new() { ItemsSource = new[] { "a", "b" }, SelectionMode = SelectionMode.Single, SelectedIndex = 1 };
        ListSelectionMenu.Attach(list);
        Window window = new() { Content = list };
        window.Show();
        try
        {
            ContextMenu menu = list.ContextMenu!;
            MenuItem unselectAll = await OpenAsync(menu, list, "Unselect All");
            Assert.False(Item(menu, "Select All").IsVisible);
            Assert.False(menu.Items.OfType<Separator>().Single().IsVisible);
            Assert.True(unselectAll.IsEnabled);
            unselectAll.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
            Assert.Null(list.SelectedItem);
            menu.Close();
        }
        finally
        {
            window.Close();
        }
    }

    private static async Task<MenuItem> OpenAsync(ContextMenu menu, ListBox owner, string header)
    {
        menu.Open(owner);
        await Ui.PumpUntilAsync(() => menu.IsOpen, "the context menu");
        return Item(menu, header);
    }

    private static MenuItem Item(ContextMenu menu, string header) => menu.Items.OfType<MenuItem>().Single(i => (string)i.Header! == header);
}
