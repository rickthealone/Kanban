using System;
using System.Collections.Generic;
using System.Data.Odbc;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace Kanban
{
    public partial class PagePointage : Window
    {
        private string[] days = { "Lundi", "Mardi", "Mercredi", "Jeudi", "Vendredi" };
        private const double NameColumnWidth = 300;
        private const double TableFontSize = 18;
        private static readonly CultureInfo fr = new CultureInfo("fr-FR");
        private readonly TextBlock[] dayHeaders = new TextBlock[5];
        private DateTime weekStart;

        public PagePointage()
        {
            InitializeComponent();
            GenerateAttendanceTable();

            // Lundi de la semaine courante
            DateTime today = DateTime.Today;
            weekStart = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
            UpdateWeekDisplay();

            try
            {
                foreach (string name in PersonnelRepository.LoadNames())
                {
                    AttendancePanel.Children.Add(CreateDataRow(name));
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException
                or OdbcException or InvalidOperationException or ArgumentException or NotSupportedException)
            {
                MessageBox.Show(this, $"Impossible de charger le personnel :\n{ex.Message}",
                    "Pointage", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PreviousWeek_Click(object sender, RoutedEventArgs e)
        {
            weekStart = weekStart.AddDays(-7);
            UpdateWeekDisplay();
        }

        private void NextWeek_Click(object sender, RoutedEventArgs e)
        {
            weekStart = weekStart.AddDays(7);
            UpdateWeekDisplay();
        }

        private void UpdateWeekDisplay()
        {
            DateTime friday = weekStart.AddDays(4);
            string month = weekStart.Month == friday.Month
                ? weekStart.ToString("MMMM yyyy", fr)
                : $"{weekStart.ToString("MMMM", fr)} / {friday.ToString("MMMM yyyy", fr)}";
            MonthText.Text = char.ToUpper(month[0], fr) + month.Substring(1);
            WeekText.Text = $"Semaine {ISOWeek.GetWeekOfYear(weekStart)}  ({weekStart:dd/MM} au {friday:dd/MM/yyyy})";

            for (int i = 0; i < 5; i++)
            {
                dayHeaders[i].Text = $"{days[i]}\n{weekStart.AddDays(i):dd/MM/yyyy}";
            }
        }

        private void GenerateAttendanceTable()
        {
            // En-tête du tableau
            var headerGrid = CreateHeaderRow();
            AttendancePanel.Children.Add(headerGrid);
        }

        private Grid CreateHeaderRow()
        {
            var grid = new Grid
            {
                Background = System.Windows.Media.Brushes.LightGray,
                Height = 40
            };

            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(NameColumnWidth) });
            for (int i = 0; i < 5; i++)
            {
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            }

            // Colonne Personne
            var personHeader = new TextBlock
            {
                Text = "Personne",
                FontSize = TableFontSize,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                FontWeight = System.Windows.FontWeights.Bold
            };
            Grid.SetColumn(personHeader, 0);
            grid.Children.Add(CreateBorder(personHeader, 0));

            // En-têtes des jours
            for (int i = 0; i < 5; i++)
            {
                var dayHeader = new TextBlock
                {
                    Text = days[i],
                    FontSize = TableFontSize,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    TextAlignment = TextAlignment.Center,
                    FontWeight = System.Windows.FontWeights.Bold
                };
                dayHeaders[i] = dayHeader;
                var border = CreateBorder(dayHeader, i + 1);
                grid.Children.Add(border);
            }

            return grid;
        }

        private Grid CreateDataRow(string personName)
        {
            var grid = new Grid
            {
                Height = 40,
                Background = System.Windows.Media.Brushes.White
            };

            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(NameColumnWidth) });
            for (int i = 0; i < 5; i++)
            {
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            }

            // Colonne Personne
            var personLabel = new TextBlock
            {
                Text = personName,
                FontSize = TableFontSize,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            var personBorder = new Border
            {
                Child = personLabel,
                BorderBrush = System.Windows.Media.Brushes.Black,
                BorderThickness = new Thickness(0, 0, 1, 1)
            };
            Grid.SetColumn(personBorder, 0);
            grid.Children.Add(personBorder);

            // Boutons pour chaque jour
            for (int dayIndex = 0; dayIndex < 5; dayIndex++)
            {
                var button = new Button
                {
                    Content = "",
                    Background = System.Windows.Media.Brushes.LightBlue,
                    Foreground = System.Windows.Media.Brushes.Black,
                    Cursor = System.Windows.Input.Cursors.Hand,
                    Margin = new Thickness(5)
                };

                int captureDayIndex = dayIndex;

                button.Click += (s, e) => OpenAttendanceDetail(personName,
                    $"{days[captureDayIndex]} {weekStart.AddDays(captureDayIndex):dd/MM/yyyy}");

                var border = new Border
                {
                    Child = button,
                    BorderBrush = System.Windows.Media.Brushes.Black,
                    BorderThickness = new Thickness(0, 0, 1, 1)
                };
                Grid.SetColumn(border, dayIndex + 1);
                grid.Children.Add(border);
            }

            return grid;
        }

        private Border CreateBorder(TextBlock content, int column)
        {
            var border = new Border
            {
                Child = content,
                BorderBrush = System.Windows.Media.Brushes.Black,
                BorderThickness = new Thickness(0, 0, 1, 0)
            };
            Grid.SetColumn(border, column);
            return border;
        }

        private void OpenAttendanceDetail(string personName, string dayName)
        {
            var detailWindow = new AttendanceDetailWindow(personName, dayName);
            detailWindow.Owner = this;
            detailWindow.ShowDialog();
        }
    }
}

