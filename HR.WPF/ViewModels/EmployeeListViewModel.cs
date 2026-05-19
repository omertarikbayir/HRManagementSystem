using HR.Core.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;

namespace HR.WPF.ViewModels
{
    public class EmployeeListViewModel : INotifyPropertyChanged
    {
        private readonly HttpClient _http = new() { BaseAddress = new Uri("https://localhost:5001") };

        public ObservableCollection<Employee> Employees { get; set; } = new();

        private Employee? _selectedEmployee;
        public Employee? SelectedEmployee
        {
            get => _selectedEmployee;
            set { _selectedEmployee = value; OnPropertyChanged(); }
        }

        public async Task LoadEmployeesAsync()
        {
            var list = await _http.GetFromJsonAsync<List<Employee>>("api/employees");
            if (list != null)
            {
                Employees.Clear();
                foreach (var e in list) Employees.Add(e);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}