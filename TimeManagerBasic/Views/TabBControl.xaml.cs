using System;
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

namespace TimeManagerBasic.Views
{
    /// <summary>
    /// Interaction logic for TabBControl.xaml
    /// </summary>
    public partial class TabBControl : UserControl
    {
        private LoginView loginView = new LoginView();
        private EmployeeManagementView employeeManagementView = new EmployeeManagementView();
        public TabBControl()
        {
            InitializeComponent();
            loginView.LoginSuccess += OnLoginSuccess;
            employeeManagementView.LogoutRequested += OnLogoutRequested;

            ContentArea.Content = loginView;
        }

        private void OnLoginSuccess()
        {
            ContentArea.Content = employeeManagementView; // Switch to employee management view on login success
        }
        private void OnLogoutRequested()
        {
            loginView.ClearFields();
            ContentArea.Content = loginView; // Return to login view
            MessageBox.Show("Logged out successfully.");
        }


    }
}
