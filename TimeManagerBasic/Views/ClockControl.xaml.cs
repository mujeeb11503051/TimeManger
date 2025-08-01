using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Newtonsoft.Json;
using System.IO;
using TimeManagerBasic.Models;

namespace TimeManagerBasic.Views
{
    public partial class ClockControl : UserControl
    {
        private DispatcherTimer _timer;
        private string currentAction;

        public ClockControl()
        {
            InitializeComponent();
            InitializeClock();
        }

        private void InitializeClock()
        {
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += UpdateClock;
            _timer.Start();
        }

        private void UpdateClock(object sender, EventArgs e)
        {
            ClockTextBlock.Text = DateTime.Now.ToString("HH:mm:ss");
            DateTextBlock.Text = DateTime.Now.ToString("dddd, MMMM dd yyyy");
        }

        private void ComeButton_Click(object sender, RoutedEventArgs e)
        {
            currentAction = "Come";
            SwitchToConfirmation("Come");
        }

        private void GoButton_Click(object sender, RoutedEventArgs e)
        {
            currentAction = "Go";
            SwitchToConfirmation("Go");
        }

        private void SwitchToConfirmation(string action)
        {
            ActionButtonsPanel.Visibility = Visibility.Collapsed;
            ConfirmationPanel.Visibility = Visibility.Visible;
            ConfirmButton.Content = action;
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            string personalNumber = PersonalNumberTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(personalNumber))
            {
                MessageBox.Show("Please enter a personal number.");
                return;
            }

            DateTime now = DateTime.Now;
            string time = now.ToString("HH:mm");
            string date = now.ToString("dd:MM");
            string dayOfWeek = now.ToString("ddd");

            // Load existing events for the date
            var existingEvents = LoadEventsForDate(personalNumber, date);
            var existingEvent = existingEvents.Find(ev => ev.Day == dayOfWeek && ev.Date == date);

            if (currentAction == "Come")
            {
                if (existingEvent != null)
                {
                    // Update the existing event's From time for 'Come'
                    existingEvent.From = time;
                    existingEvent.Till = null; // Reset Till time for new Come
                    existingEvent.TotalHours = 0; // Reset total hours for calculation
                }
                else
                {
                    // Create new event for 'Come'
                    existingEvent = new EmployeeEvent
                    {
                        Day = dayOfWeek,
                        Date = date,
                        From = time,
                        Till = null, // Till will be set later
                        TotalHours = 0,
                        TotalSoFar = 0,
                        Comment = "Come"
                    };
                }
            }
            else if (currentAction == "Go")
            {
                if (existingEvent != null && existingEvent.From != null)
                {
                    // Update Till time for the existing event
                    existingEvent.Till = time; // Set the 'Go' time
                    // Calculate total hours between From and Till
                    TimeSpan fromTime = TimeSpan.Parse(existingEvent.From);
                    TimeSpan tillTime = TimeSpan.Parse(existingEvent.Till);
                    existingEvent.TotalHours = (tillTime - fromTime).TotalHours; // Calculate duration
                }
                else
                {
                    MessageBox.Show("No 'Come' event found for this date. Please add a 'Come' event first.");
                    return;
                }
            }

            // Save the updated event
            SaveEventToJson(personalNumber, existingEvent);

            MessageBox.Show($"Event '{currentAction}' recorded for employee {personalNumber}.");

            ResetToInitialState();
        }

        private List<EmployeeEvent> LoadEventsForDate(string personalNumber, string date)
        {
            string fileName = $"{personalNumber}_events.json";
            List<EmployeeEvent> events = new List<EmployeeEvent>();

            if (File.Exists(fileName))
            {
                var jsonData = File.ReadAllText(fileName);
                events = JsonConvert.DeserializeObject<List<EmployeeEvent>>(jsonData) ?? new List<EmployeeEvent>();
            }

            return events.FindAll(ev => ev.Date == date);
        }

        private void SaveEventToJson(string personalNumber, EmployeeEvent employeeEvent)
        {
            string fileName = $"{personalNumber}_events.json";
            List<EmployeeEvent> events = new List<EmployeeEvent>();

            // Load existing events from the file
            if (File.Exists(fileName))
            {
                var jsonData = File.ReadAllText(fileName);
                events = JsonConvert.DeserializeObject<List<EmployeeEvent>>(jsonData) ?? new List<EmployeeEvent>();
            }

            // Remove existing event for the same date and day before adding the updated event
            events.RemoveAll(ev => ev.Date == employeeEvent.Date && ev.Day == employeeEvent.Day);

            // Add the updated event
            events.Add(employeeEvent);
            File.WriteAllText(fileName, JsonConvert.SerializeObject(events, Formatting.Indented));
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            ResetToInitialState();
        }

        private void ResetToInitialState()
        {
            ActionButtonsPanel.Visibility = Visibility.Visible;
            ConfirmationPanel.Visibility = Visibility.Collapsed;
            PersonalNumberTextBox.Text = string.Empty;
        }
    }
}