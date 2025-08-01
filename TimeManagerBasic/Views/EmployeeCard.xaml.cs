using System.Windows;
using System.Windows.Controls;
using TimeManagerBasic.Models;

namespace TimeManagerBasic.Views
{
    public partial class EmployeeCard : UserControl
    {
        public Employee Employee { get; private set; }

        public EmployeeCard(Employee employee)
        {
            InitializeComponent();
            Employee = employee; // Assign the employee to the Employee property
            SetEmployeeData(employee);
        }

        private void SetEmployeeData(Employee employee)
        {
            NameTextBlock.Text = $"Name: {employee.Name}";
            PersonalNumberTextBlock.Text = $"Personal Number: {employee.PersonalNumber}";
            WorkingHoursTextBlock.Text = $"Working Hours: {employee.WorkingHours}";
        }

        private void AddEventButton_Click(object sender, RoutedEventArgs e)
        {
            // Ensure the Employee property is not null before using it
            if (Employee == null)
            {
                MessageBox.Show("Employee is not initialized.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Pass the personal number of the employee to the AddEventDialog
            var addEventDialog = new AddEventDialog(Employee.PersonalNumber);
            if (addEventDialog.ShowDialog() == true)
            {
                // Access the EmployeeEvent object that was created
                var employeeEvent = addEventDialog.Event;

                // Check if employeeEvent is not null before accessing its properties
                if (employeeEvent != null)
                {
                    MessageBox.Show($"Added event for {Employee.Name}: {employeeEvent.Comment} on {employeeEvent.Date} from {employeeEvent.From} to {employeeEvent.Till}. Total hours: {employeeEvent.TotalHours:F2}, Total so far this month: {employeeEvent.TotalSoFar:F2}.");
                }
                else
                {
                    MessageBox.Show("Failed to add event. Please try again.");
                }
            }
        }

        private void ViewEventsButton_Click(object sender, RoutedEventArgs e)
        {
            // Ensure the Employee property is not null before using it
            if (Employee == null)
            {
                MessageBox.Show("Employee is not initialized.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Open the ViewEventsDialog for the current employee
            var viewEventsDialog = new ViewEventsDialog(Employee.PersonalNumber);
            viewEventsDialog.ShowDialog();
        }
    }
}