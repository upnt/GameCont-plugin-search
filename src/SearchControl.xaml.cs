using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using GameCont.Models;
using GameCont.Plugins;

namespace GameCont.Plugin.Search;

public partial class SearchControl : UserControl, IGameFilterControl
{
    readonly IGameFilterHost _host;
    Window? _window;

    public SearchControl(IGameFilterHost host)
    {
        _host = host;
        InitializeComponent();
    }

    public FrameworkElement View => this;

    public bool Matches(Game game)
    {
        var query = SearchBox.Text.Trim();
        return query.Length == 0
               || game.DisplayName.Contains(query, StringComparison.CurrentCultureIgnoreCase)
               || game.Name.Contains(query, StringComparison.CurrentCultureIgnoreCase);
    }

    void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => _host.Refresh();

    // Ctrl+F は、ウィンドウのどこにいても効くようにする
    void OnLoaded(object sender, RoutedEventArgs e)
    {
        OnUnloaded(sender, e);
        _window = Window.GetWindow(this);
        if (_window != null) _window.PreviewKeyDown += Window_PreviewKeyDown;
    }

    void OnUnloaded(object sender, RoutedEventArgs e)
    {
        if (_window != null) _window.PreviewKeyDown -= Window_PreviewKeyDown;
        _window = null;
    }

    void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control)
        {
            SearchBox.Focus();
            SearchBox.SelectAll();
            e.Handled = true;
        }
        else if (e.Key == Key.Escape && SearchBox.IsKeyboardFocused)
        {
            SearchBox.Clear();
            e.Handled = true;
        }
    }
}
