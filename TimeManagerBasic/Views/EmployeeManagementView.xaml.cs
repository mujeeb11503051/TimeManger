using Newtonsoft.Json;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TimeManagerBasic.Models;

namespace TimeManagerBasic.Views
{
    /// <summary>
    /// Interaction logic for EmployeeManagementView.xaml
    /// </summary>
    public partial class EmployeeManagementView : UserControl
    {
        public event Action LogoutRequested;
        private const string EmployeeJsonFile = "employees.json";
        public EmployeeManagementView()
        {
            InitializeComponent();
            LoadEmployeesFromJson();
        }
        private void LoadEmployeesFromJson()
        {
            if (File.Exists(EmployeeJsonFile))
            {
                var jsonData = File.ReadAllText(EmployeeJsonFile);
                var employees = JsonConvert.DeserializeObject<List<Employee>>(jsonData);

                if (employees != null)
                {
                    foreach (var employee in employees)
                    {
                        AddEmployeeCard(employee);
                    }
                }
            }
        }
        private void AddEmployeeButton_Click(object sender, RoutedEventArgs e)
        {
            var addEmployeeDialog = new AddEmployeeDialog();
            if (addEmployeeDialog.ShowDialog() == true) // Open the dialog and check if the user clicked "Add"
            {
                AddEmployeeCard(addEmployeeDialog.NewEmployee);
            }
        }

        private void AddEmployeeCard(Employee employee)
        {
            // Use the EmployeeCard UserControl
            var employeeCard = new EmployeeCard(employee);
            EmployeeCardsPanel.Children.Add(employeeCard);
        }
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            LogoutRequested?.Invoke(); // Notify TabBControl of logout request
        }
    }
}
