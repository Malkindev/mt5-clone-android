using Avalonia.Controls;
using MT5Clone.App.ViewModels;

namespace MT5Clone.App.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();

        if (DataContext is MainViewModel viewModel &&
            viewModel.OpenAlgoHost == "http://127.0.0.1:5000")
        {
            viewModel.OpenAlgoHost = string.Empty;
        }
    }

    private void QuotesListBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (DataContext is not MainViewModel viewModel ||
            sender is not ListBox { SelectedItem: MarketWatchSymbolItem selected })
        {
            return;
        }

        viewModel.Chart.SetSymbol(selected.Name);
        viewModel.Terminal.OrderSymbol = selected.Name;
    }
}
