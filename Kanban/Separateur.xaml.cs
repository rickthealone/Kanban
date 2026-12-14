using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Kanban
{
    /// <summary>
    /// Logique d'interaction pour Separateur.xaml
    /// </summary>
    public partial class Separateur : UserControl
    {
        public Separateur()
        {
            InitializeComponent();
            this.DataContextChanged += Separateur_DataContextChanged;
        }

        private void Separateur_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (this.DataContext is RowItem rowItem && rowItem.IsSeparator)
                {
                    Label1.Content = rowItem.SeparatorText;
                    if (!string.IsNullOrEmpty(rowItem.SeparatorColor))
                    {
                        Label1.Background = (SolidColorBrush)(new System.Windows.Media.BrushConverter().ConvertFromString(rowItem.SeparatorColor));
                    }
                }
            }
            catch
            {
                // Silently ignore
            }
        }
    }
}

