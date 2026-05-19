using System.Windows;

namespace HR.WPF
{
    public partial class EmployeeListWindow : Window
    {
    public EmployeeListWindow()
    {
        InitializeComponent();
        var vm = new ViewModels.EmployeeListViewModel();
        DataContext = vm;
        Loaded += async (_, __) => await vm.LoadEmployeesAsync();
    }
    }
}