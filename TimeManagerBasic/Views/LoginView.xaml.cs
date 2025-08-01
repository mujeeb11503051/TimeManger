using System;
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
using Newtonsoft.Json;



namespace TimeManagerBasic.Views
{
    /// <summary>
    /// Interaction logic for LoginView.xaml
    /// </summary>
    public partial class LoginView : UserControl
    {
        public event Action LoginSuccess;

        private string adminUsername;
        private string adminPassword;

        public LoginView()
        {
            InitializeComponent();
            LoadAdminCredentials();
        }
        private void LoadAdminCredentials()
        {
            try
            {
                string jsonFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "adminCredentials.json");
                string jsonData = File.ReadAllText(jsonFilePath);
                dynamic credentials = JsonConvert.DeserializeObject(jsonData);
                adminUsername = credentials.Username;
                adminPassword = credentials.Password;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading admin credentials: {ex.Message}");
            }
        }



        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string hardcodedID = "abc";
            string hardcodedPassword = "123";

            if (txtID.Text == hardcodedID && txtPassword.Password == hardcodedPassword)
            {
                MessageBox.Show("Login Successful!");
                LoginSuccess?.Invoke(); // Trigger login success event
            }
            else
            {
                MessageBox.Show("Invalid ID or Password. Please try again.");
            }
        }
        public void ClearFields()
        {
            txtID.Text = "";
            txtPassword.Password = "";
        }
    }
}
