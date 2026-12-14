using System;
using System.Windows;

namespace Kanban
{
    public partial class AttendanceDetailWindow : Window
    {
        public string Result { get; set; } = "Cancel";

        public AttendanceDetailWindow(string personName, string dayName)
        {
            InitializeComponent();
            PersonDayLabel.Text = $"{personName} - {dayName}";
        }

        private void PresentButton_Click(object sender, RoutedEventArgs e)
        {
            Result = "Present";
            this.Close();
        }

        private void AbsentButton_Click(object sender, RoutedEventArgs e)
        {
            Result = "Absent";
            this.Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Result = "Cancel";
            this.Close();
        }
    }
}
