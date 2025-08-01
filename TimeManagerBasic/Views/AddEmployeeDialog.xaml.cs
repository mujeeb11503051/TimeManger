using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using System.Windows;
using TimeManagerBasic.Models;
using System.Windows.Controls;

namespace TimeManagerBasic.Views
{
    public partial class AddEmployeeDialog : Window
    {
        public Employee NewEmployee { get; private set; }
        private const string EmployeeJsonFile = "employees.json";

        public AddEmployeeDialog()
        {
            InitializeComponent();
            NewEmployee = new Employee();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            NewEmployee.Name = txtName.Text;
            NewEmployee.PersonalNumber = txtPersonalNumber.Text;
            NewEmployee.WorkingHours = txtWorkingHours.Text;

            SaveEmployeeToJson(NewEmployee);

            DialogResult = true;
            Close();
        }

        private void SaveEmployeeToJson(Employee employee)
        {
            List<Employee> employees = new List<Employee>();

            if (File.Exists(EmployeeJsonFile))
            {
                var jsonData = File.ReadAllText(EmployeeJsonFile);
                employees = JsonConvert.DeserializeObject<List<Employee>>(jsonData) ?? new List<Employee>();
            }

            employees.Add(employee);
            File.WriteAllText(EmployeeJsonFile, JsonConvert.SerializeObject(employees, Formatting.Indented));
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox != null && (textBox.Text == "Name" || textBox.Text == "Personal Number" || textBox.Text == "Working Hours per Contract"))
            {
                textBox.Text = "";
                textBox.Foreground = SystemColors.ControlTextBrush;
            }
        }

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox != null && string.IsNullOrWhiteSpace(textBox.Text))
            {
                if (textBox == txtName)
                    textBox.Text = "Name";
                else if (textBox == txtPersonalNumber)
                    textBox.Text = "Personal Number";
                else if (textBox == txtWorkingHours)
                    textBox.Text = "Working Hours per Contract";

                textBox.Foreground = SystemColors.GrayTextBrush;
            }
        }
    }
}