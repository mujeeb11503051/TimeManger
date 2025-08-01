using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Newtonsoft.Json;
using TimeManagerBasic.Models;

namespace TimeManagerBasic.Views
{
    public partial class AddEventDialog : Window
    {
        public EmployeeEvent Event { get; private set; }
        private string personalNumber;

        public AddEventDialog(string personalNumber)
        {
            InitializeComponent();
            this.personalNumber = personalNumber;
            InitializeTimePickers();
        }

        private void InitializeTimePickers()
        {
            for (int hour = 0; hour < 24; hour++)
            {
                for (int minute = 0; minute < 60; minute += 30) // 30-minute intervals
                {
                    string time = $"{hour:D2}:{minute:D2}";
                    StartTimePicker.Items.Add(time);
                }
            }
        }

        private void StartTimePicker_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (StartTimePicker.SelectedItem != null)
            {
                StartTimeTextBox.Text = StartTimePicker.SelectedItem.ToString();
            }
        }

        private void OpenStartDatePicker(object sender, RoutedEventArgs e)
        {
            var calendar = new Calendar();
            var calendarWindow = new Window
            {
                Content = calendar,
                Width = 250,
                Height = 250,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            calendar.SelectedDatesChanged += (s, args) =>
            {
                if (calendar.SelectedDate.HasValue)
                {
                    StartDateTextBox.Text = calendar.SelectedDate.Value.ToString("von dd.MM.yyyy");
                    calendarWindow.Close();
                }
            };
            calendarWindow.ShowDialog();
        }

        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            if (Enum.TryParse((EventTypeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString(), out EventType eventType))
            {
                DateTime startDate;
                TimeSpan startTime;

                if (DateTime.TryParseExact(StartDateTextBox.Text.Replace("von ", ""), "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out startDate) &&
                    TimeSpan.TryParse(StartTimeTextBox.Text, out startTime))
                {
                    string dayOfWeek = startDate.ToString("ddd");
                    string date = startDate.ToString("dd:MM");
                    string from = StartTimeTextBox.Text;

                    // Load existing events for the date
                    var existingEvents = LoadEventsForDate(personalNumber, date);

                    // Check if there is already an event for the date
                    var existingEvent = existingEvents.Find(ev => ev.Day == dayOfWeek && ev.Date == date);

                    if (eventType == EventType.Come)
                    {
                        if (existingEvent != null)
                        {
                            // Update the existing event's From time for 'Come'
                            existingEvent.From = from;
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
                                From = from,
                                Till = null, // Till will be set later
                                TotalHours = 0,
                                TotalSoFar = CalculateTotalHoursSoFar(startDate, 0, personalNumber),
                                Comment = ""
                            };
                        }
                    }
                    else if (eventType == EventType.Go)
                    {
                        if (existingEvent != null && existingEvent.From != null)
                        {
                            // Update Till time for the existing event
                            existingEvent.Till = from; // Set the 'Go' time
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
                    else
                    {
                        // For events like Seminar, Vacation, Sick Leave, etc.
                        existingEvent = new EmployeeEvent
                        {
                            Day = dayOfWeek,
                            Date = date,
                            From = null,
                            Till = null,
                            TotalHours = 0,
                            TotalSoFar = CalculateTotalHoursSoFar(startDate, 0, personalNumber),
                            Comment = eventType.ToString()
                        };
                    }

                    // Ensure we are not overwriting existing events
                    if (existingEvent != null)
                    {
                        SaveEventToJson(personalNumber, existingEvent);
                        Event = existingEvent; // Assign the event to the public property
                    }

                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Please enter a valid start date and time.");
                }
            }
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

        private double CalculateTotalHoursSoFar(DateTime currentDate, double currentEventHours, string personalNumber)
        {
            string fileName = $"{personalNumber}_events.json";
            double totalSoFar = currentEventHours;

            if (File.Exists(fileName))
            {
                var jsonData = File.ReadAllText(fileName);
                var events = JsonConvert.DeserializeObject<List<EmployeeEvent>>(jsonData) ?? new List<EmployeeEvent>();

                foreach (var ev in events)
                {
                    DateTime eventDate;
                    if (DateTime.TryParseExact(ev.Date, "dd:MM", null, System.Globalization.DateTimeStyles.None, out eventDate))
                    {
                        if (eventDate.Month == currentDate.Month && eventDate.Year == currentDate.Year)
                        {
                            totalSoFar += ev.TotalHours;
                        }
                    }
                }
            }

            return totalSoFar;
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            var textBox = sender as TextBox;
            if (textBox != null && (textBox.Text == "von DD.MM.YYYY" || textBox.Text == "HH:MM"))
            {
                textBox.Text = "";
                textBox.Foreground = SystemColors.ControlTextBrush;
            }
        }

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var textBox = sender as TextBox;
            if (textBox != null && string.IsNullOrWhiteSpace(textBox.Text))
            {
                if (textBox == StartDateTextBox)
                    textBox.Text = "von DD.MM.YYYY";
                else if (textBox == StartTimeTextBox)
                    textBox.Text = "HH:MM";

                textBox.Foreground = SystemColors.GrayTextBrush;
            }
        }
    }
}