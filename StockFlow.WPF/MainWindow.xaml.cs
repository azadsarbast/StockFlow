using System.Windows;
using StockFlow.WPF.ViewModels;

namespace StockFlow.WPF;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}