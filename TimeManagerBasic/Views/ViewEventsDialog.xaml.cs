using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using Newtonsoft.Json;
using TimeManagerBasic.Models;

namespace TimeManagerBasic.Views
{
    public partial class ViewEventsDialog : Window
    {
        public ViewEventsDialog(string personalNumber)
        {
            InitializeComponent();
            LoadEvents(personalNumber);
        }

        private void LoadEvents(string personalNumber)
        {
            string fileName = $"{personalNumber}_events.json";
            List<EmployeeEvent> events = new List<EmployeeEvent>();

            if (File.Exists(fileName))
            {
                var jsonData = File.ReadAllText(fileName);
                events = JsonConvert.DeserializeObject<List<EmployeeEvent>>(jsonData) ?? new List<EmployeeEvent>();

                // Filter events for the current month
                var currentMonthEvents = events.Where(ev => DateTime.TryParseExact(ev.Date, "dd:MM", null, System.Globalization.DateTimeStyles.None, out DateTime eventDate)
                                                            && eventDate.Month == DateTime.Now.Month
                                                            && eventDate.Year == DateTime.Now.Year).ToList();

                EventsDataGrid.ItemsSource = currentMonthEvents;
            }
            else
            {
                MessageBox.Show("No events found for this employee.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}