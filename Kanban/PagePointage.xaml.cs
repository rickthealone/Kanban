using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace Kanban
{
    public partial class PagePointage : Window
    {
        private string[] days = { "Lundi", "Mardi", "Mercredi", "Jeudi", "Vendredi" };
        private int numberOfPeople = 40;

        public PagePointage()
        {
            InitializeComponent();
            GenerateAttendanceTable();
        }

        private void GenerateAttendanceTable()
        {
            // En-tête du tableau
            var headerGrid = CreateHeaderRow();
            AttendancePanel.Children.Add(headerGrid);

            // Lignes de données
            for (int personId = 1; personId <= numberOfPeople; personId++)
            {
                var rowGrid = CreateDataRow(personId, $"Personne {personId}");
                AttendancePanel.Children.Add(rowGrid);
            }
        }

        private Grid CreateHeaderRow()
        {
            var grid = new Grid
            {
                Background = System.Windows.Media.Brushes.LightGray,
                Height = 40
            };

            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            for (int i = 0; i < 5; i++)
            {
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            }

            // Colonne Personne
            var personHeader = new TextBlock
            {
                Text = "Personne",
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
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    FontWeight = System.Windows.FontWeights.Bold
                };
                var border = CreateBorder(dayHeader, i + 1);
                grid.Children.Add(border);
            }

            return grid;
        }

        private Grid CreateDataRow(int personId, string personName)
        {
            var grid = new Grid
            {
                Height = 40,
                Background = System.Windows.Media.Brushes.White
            };

            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            for (int i = 0; i < 5; i++)
            {
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            }

            // Colonne Personne
            var personLabel = new TextBlock
            {
                Text = personName,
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

                int capturePersonId = personId;
                int captureDayIndex = dayIndex;

                button.Click += (s, e) => OpenAttendanceDetail(capturePersonId, personName, days[captureDayIndex]);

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

        private void OpenAttendanceDetail(int personId, string personName, string dayName)
        {
            var detailWindow = new AttendanceDetailWindow(personName, dayName);
            detailWindow.Owner = this;
            detailWindow.ShowDialog();
        }
    }
}

