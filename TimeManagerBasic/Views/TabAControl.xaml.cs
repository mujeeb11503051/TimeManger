using System.Windows;
using System.Windows.Controls;

namespace TimeManagerBasic.Views
{
    /// <summary>
    /// Interaction logic for TabAControl.xaml
    /// </summary>
    public partial class TabAControl : UserControl
    {
        private ClockControl clockControl = new ClockControl();

        public TabAControl()
        {
            InitializeComponent();
            ContentArea.Content = clockControl; // Set ClockControl as the content
        }
    }
}