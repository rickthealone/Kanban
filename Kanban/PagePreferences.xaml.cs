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
using System.Windows.Shapes;

namespace Kanban
{
    /// <summary>
    /// Logique d'interaction pour PagePreferences.xaml
    /// </summary>

    public class Preferences
    {
        public string C1T { get; set; }
        public string C2T { get; set; }
        public string C3T { get; set; }
        public string C4T { get; set; }
        public string C5T { get; set; }
        public string C6T { get; set; }
        public string C7T { get; set; }
        public string C8T { get; set; }
        public string C9T { get; set; }
        public string C10T { get; set; }
        public string C11T { get; set; }
        public string C12T { get; set; }
        public string C13T { get; set; }
        public string C14T { get; set; }
        public string C15T { get; set; }
        public string C16T { get; set; }
        public string C1C { get; set; }
        public string C2C { get; set; }
        public string C3C { get; set; }
        public string C4C { get; set; }
        public string C5C { get; set; }
        public string C6C { get; set; }
        public string C7C { get; set; }
        public string C8C { get; set; }
        public string C9C { get; set; }
        public string C10C { get; set; }
        public string C11C { get; set; }
        public string C12C { get; set; }
        public string C13C { get; set; }
        public string C14C { get; set; }
        public string C15C { get; set; }
        public string C16C { get; set; }
        public string C1R { get; set; }
        public string C2R { get; set; }
        public string C3R { get; set; }
        public string C4R { get; set; }
        public string C5R { get; set; }
        public string C6R { get; set; }
        public string C7R { get; set; }
        public string C8R { get; set; }
        public string C9R { get; set; }
        public string C10R { get; set; }
        public string C11R { get; set; }
        public string C12R { get; set; }
        public string C13R { get; set; }
        public string C14R { get; set; }
        public string C15R { get; set; }
        public string C16R { get; set; }
        public string C2E { get; set; }
        public string C3E { get; set; }
        public string C4E { get; set; }
        public string C5E { get; set; }
        public string C6E { get; set; }
        public string C7E { get; set; }
        public string C8E { get; set; }
        public string C9E { get; set; }
        public string C10E { get; set; }
        public string C11E { get; set; }
        public string C12E { get; set; }
        public string C13E { get; set; }
        public string C14E { get; set; }
        public string C15E { get; set; }
        public string C2A { get; set; }
        public string C3A { get; set; }
        public string C4A { get; set; }
        public string C5A { get; set; }
        public string C6A { get; set; }
        public string C7A { get; set; }
        public string C8A { get; set; }
        public string C9A { get; set; }
        public string C10A { get; set; }
        public string C11A { get; set; }
        public string C12A { get; set; }
        public string C13A { get; set; }
        public string C14A { get; set; }
        public string C15A { get; set; }
        public string CEC { get; set; }
        public string CEA { get; set; }
        public string CTRAV { get; set; }
        public string CANNU { get; set; }
        public string CZERO { get; set; }
        public bool? CS2 { get; set; } = true;
        public bool? CS3 { get; set; } = true;
        public bool? CS4 { get; set; } = true;
        public bool? CS5 { get; set; } = true;
        public bool? CS6 { get; set; } = true;
        public bool? CS7 { get; set; } = true;
        public bool? CS8 { get; set; } = true;
        public bool? CS9 { get; set; } = true;
        public bool? CS10 { get; set; } = true;
        public bool? CS11 { get; set; } = true;
        public bool? CS12 { get; set; } = true;
            public bool? CS13 { get; set; } = true;
            public bool? CS14 { get; set; } = true;
            public bool? CS15 { get; set; } = true;
            public string EmplCartesActives { get; set; }
            public string EmplCartesArchivees { get; set; }
            public string EmplBaseDonnees { get; set; }
            public string EmplPointage { get; set; }
            public string EmplEconomiseur { get; set; }
            public string EmplCapture { get; set; }
            public string DelaiActuCartes { get; set; }
            public string DelaiCapture { get; set; }
            public string DelaiEconomiseur { get; set; }

        }
    public partial class PagePreferences : Window
    {
        public event EventHandler? PreferencesSaved;

        public PagePreferences()
        {
            InitializeComponent();
            // Charger les préférences depuis le fichier Json
            if (System.IO.File.Exists(PreferencesPath.FilePath))
            {
                string json = System.IO.File.ReadAllText(PreferencesPath.FilePath);
                var preferences = System.Text.Json.JsonSerializer.Deserialize<Preferences>(json);
                // Remplir les champs de saisie avec les valeurs des préférences
                C1T.Text = preferences.C1T;
                C2T.Text = preferences.C2T;
                C3T.Text = preferences.C3T;
                C4T.Text = preferences.C4T;
                C5T.Text = preferences.C5T;
                C6T.Text = preferences.C6T;
                C7T.Text = preferences.C7T;
                C8T.Text = preferences.C8T;
                C9T.Text = preferences.C9T;
                C10T.Text = preferences.C10T;
                C11T.Text = preferences.C11T;
                C12T.Text = preferences.C12T;
                C13T.Text = preferences.C13T;
                C14T.Text = preferences.C14T;
                C15T.Text = preferences.C15T;
                C16T.Text = preferences.C16T;
                C1C.Text = preferences.C1C;
                C2C.Text = preferences.C2C;
                C3C.Text = preferences.C3C;
                C4C.Text = preferences.C4C;
                C5C.Text = preferences.C5C;
                C6C.Text = preferences.C6C;
                C7C.Text = preferences.C7C;
                C8C.Text = preferences.C8C;
                C9C.Text = preferences.C9C;
                C10C.Text = preferences.C10C;
                C11C.Text = preferences.C11C;
                C12C.Text = preferences.C12C;
                C13C.Text = preferences.C13C;
                C14C.Text = preferences.C14C;
                C15C.Text = preferences.C15C;
                C16C.Text = preferences.C16C;
                C1R.Text = preferences.C1R;
                C2R.Text = preferences.C2R;
                C3R.Text = preferences.C3R;
                C4R.Text = preferences.C4R;
                C5R.Text = preferences.C5R;
                C6R.Text = preferences.C6R;
                C7R.Text = preferences.C7R;
                C8R.Text = preferences.C8R;
                C9R.Text = preferences.C9R;
                C10R.Text = preferences.C10R;
                C11R.Text = preferences.C11R;
                C12R.Text = preferences.C12R;
                C13R.Text = preferences.C13R;
                C14R.Text = preferences.C14R;
                C15R.Text = preferences.C15R;
                C16R.Text = preferences.C16R;
                C2E.Text = preferences.C2E;
                C3E.Text = preferences.C3E;
                C4E.Text = preferences.C4E;
                C5E.Text = preferences.C5E;
                C6E.Text = preferences.C6E;
                C7E.Text = preferences.C7E;
                C8E.Text = preferences.C8E;
                C9E.Text = preferences.C9E;
                C10E.Text = preferences.C10E;
                C11E.Text = preferences.C11E;
                C12E.Text = preferences.C12E;
                C13E.Text = preferences.C13E;
                C14E.Text = preferences.C14E;
                C15E.Text = preferences.C15E;
                C2A.Text = preferences.C2A;
                C3A.Text = preferences.C3A;
                C4A.Text = preferences.C4A;
                C5A.Text = preferences.C5A;
                C6A.Text = preferences.C6A;
                C7A.Text = preferences.C7A;
                C8A.Text = preferences.C8A;
                C9A.Text = preferences.C9A;
                C10A.Text = preferences.C10A;
                C11A.Text = preferences.C11A;
                C12A.Text = preferences.C12A;
                C13A.Text = preferences.C13A;
                C14A.Text = preferences.C14A;
                C15A.Text = preferences.C15A;
                CEC.Text = preferences.CEC;
                CEA.Text = preferences.CEA;
                CTrav.Text = preferences.CTRAV;
                CAnnu.Text = preferences.CANNU;
                CZF.Text = preferences.CZERO;
                CS2.IsChecked = preferences.CS2 ?? true;
                CS3.IsChecked = preferences.CS3 ?? true;
                CS4.IsChecked = preferences.CS4 ?? true;
                CS5.IsChecked = preferences.CS5 ?? true;
                CS6.IsChecked = preferences.CS6 ?? true;
                CS7.IsChecked = preferences.CS7 ?? true;
                CS8.IsChecked = preferences.CS8 ?? true;
                CS9.IsChecked = preferences.CS9 ?? true;
                CS10.IsChecked = preferences.CS10 ?? true;
                CS11.IsChecked = preferences.CS11 ?? true;
                CS12.IsChecked = preferences.CS12 ?? true;
                CS13.IsChecked = preferences.CS13 ?? true;
                        CS14.IsChecked = preferences.CS14 ?? true;
                        CS15.IsChecked = preferences.CS15 ?? true;
                        // Charger les chemins des emplacements
                        EmplCartesActives.Text = preferences.EmplCartesActives ?? "";
                        EmplCartesArchivees.Text = preferences.EmplCartesArchivees ?? "";
                        EmplBaseDonnees.Text = preferences.EmplBaseDonnees ?? "";
                        EmplPointage.Text = preferences.EmplPointage ?? "";
                        EmplEconomiseur.Text = preferences.EmplEconomiseur ?? "";
                        EmplCapture.Text = preferences.EmplCapture ?? "";
                        // Charger les délais
                        DelaiActuCartes.Text = preferences.DelaiActuCartes ?? "";
                        DelaiCapture.Text = preferences.DelaiCapture ?? "";
                        DelaiEconomiseur.Text = preferences.DelaiEconomiseur ?? "";
                    }
                }
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Sauvegarder les préférences dans un fichier Json
            //Récupérer les valeurs des champs de saisie
            //récupère les valeurs titre des colonnes
            string ValeurC1T= C1T.Text;
            string ValeurC2T = C2T.Text;
            string ValeurC3T = C3T.Text;
            string ValeurC4T = C4T.Text;
            string ValeurC5T = C5T.Text;
            string ValeurC6T = C6T.Text;
            string ValeurC7T = C7T.Text;
            string ValeurC8T = C8T.Text;
            string ValeurC9T = C9T.Text;
            string ValeurC10T = C10T.Text;
            string ValeurC11T = C11T.Text;
            string ValeurC12T = C12T.Text;
            string ValeurC13T = C13T.Text;
            string ValeurC14T = C14T.Text;
            string ValeurC15T = C15T.Text;
            string ValeurC16T = C16T.Text;
            //Récupère les valeurs couleur des colonnes
            string ValeurC1C = C1C.Text;
            string ValeurC2C = C2C.Text;
            string ValeurC3C = C3C.Text;
            string ValeurC4C = C4C.Text;
            string ValeurC5C = C5C.Text;
            string ValeurC6C = C6C.Text;
            string ValeurC7C = C7C.Text;
            string ValeurC8C = C8C.Text;
            string ValeurC9C = C9C.Text;
            string ValeurC10C = C10C.Text;
            string ValeurC11C = C11C.Text;
            string ValeurC12C = C12C.Text;
            string ValeurC13C = C13C.Text;
            string ValeurC14C = C14C.Text;
            string ValeurC15C = C15C.Text;
            string ValeurC16C = C16C.Text;
            //récupère les valeurs références des colonnes
            string ValeurC1R = C1R.Text;
            string ValeurC2R = C2R.Text;
            string ValeurC3R = C3R.Text;
            string ValeurC4R = C4R.Text;
            string ValeurC5R = C5R.Text;
            string ValeurC6R = C6R.Text;
            string ValeurC7R = C7R.Text;
            string ValeurC8R = C8R.Text;
            string ValeurC9R = C9R.Text;
            string ValeurC10R = C10R.Text;
            string ValeurC11R = C11R.Text;
            string ValeurC12R = C12R.Text;
            string ValeurC13R = C13R.Text;
            string ValeurC14R = C14R.Text;
            string ValeurC15R = C15R.Text;
            string ValeurC16R = C16R.Text;
            //récupère les position "En cours" des colonnes
            string ValeurC2E = C2E.Text;
            string ValeurC3E = C3E.Text;
            string ValeurC4E = C4E.Text;
            string ValeurC5E = C5E.Text;
            string ValeurC6E = C6E.Text;
            string ValeurC7E = C7E.Text;
            string ValeurC8E = C8E.Text;
            string ValeurC9E = C9E.Text;
            string ValeurC10E = C10E.Text;
            string ValeurC11E = C11E.Text;
            string ValeurC12E = C12E.Text;
            string ValeurC13E = C13E.Text;
            string ValeurC14E = C14E.Text;
            string ValeurC15E = C15E.Text;
            //récupère les position "En Attente" des colonnes  
            string ValeurC2A = C2A.Text;
            string ValeurC3A = C3A.Text;
            string ValeurC4A = C4A.Text;
            string ValeurC5A = C5A.Text;
            string ValeurC6A = C6A.Text;
            string ValeurC7A = C7A.Text;
            string ValeurC8A = C8A.Text;
            string ValeurC9A = C9A.Text;
            string ValeurC10A = C10A.Text;
            string ValeurC11A = C11A.Text;
            string ValeurC12A = C12A.Text;
            string ValeurC13A = C13A.Text;
            string ValeurC14A = C14A.Text;
            string ValeurC15A = C15A.Text;
            //Récupère les valeurs des couleurs des séparateurs En cours et En Attente
            string ValeurCEC = CEC.Text;
            string ValeurCEA = CEA.Text;
            //Récupère les valeurs des couleurs des Travaux, annuels et ZF
            string ValeurCTRAV = CTrav.Text;
            string ValeurCANNU = CAnnu.Text;
            string ValeurCZERO = CZF.Text;
            //Récupère les valeurs des checkboxes pour les séparateurs
            bool ValeurCS2 = CS2.IsChecked ?? true;
            bool ValeurCS3 = CS3.IsChecked ?? true;
            bool ValeurCS4 = CS4.IsChecked ?? true;
            bool ValeurCS5 = CS5.IsChecked ?? true;
            bool ValeurCS6 = CS6.IsChecked ?? true;
            bool ValeurCS7 = CS7.IsChecked ?? true;
            bool ValeurCS8 = CS8.IsChecked ?? true;
            bool ValeurCS9 = CS9.IsChecked ?? true;
            bool ValeurCS10 = CS10.IsChecked ?? true;
            bool ValeurCS11 = CS11.IsChecked ?? true;
            bool ValeurCS12 = CS12.IsChecked ?? true;
            bool ValeurCS13 = CS13.IsChecked ?? true;
            bool ValeurCS14 = CS14.IsChecked ?? true;
            bool ValeurCS15 = CS15.IsChecked ?? true;
            //Récupère les valeurs des chemins des emplacements
            string ValeurEmplCartesActives = EmplCartesActives.Text;
            string ValeurEmplCartesArchivees = EmplCartesArchivees.Text;
            string ValeurEmplBaseDonnees = EmplBaseDonnees.Text;
            string ValeurEmplPointage = EmplPointage.Text;
            string ValeurEmplEconomiseur = EmplEconomiseur.Text;
            string ValeurEmplCapture = EmplCapture.Text;
            //Récupère les valeurs des délais
            string ValeurDelaiActuCartes = DelaiActuCartes.Text;
            string ValeurDelaiCapture = DelaiCapture.Text;
            string ValeurDelaiEconomiseur = DelaiEconomiseur.Text;


            // Créer un objet de préférences
            var preferences = new Preferences
            {
                C1T = ValeurC1T,
                C2T = ValeurC2T,
                C3T = ValeurC3T,
                C4T = ValeurC4T,
                C5T = ValeurC5T,
                C6T = ValeurC6T,
                C7T = ValeurC7T,
                C8T = ValeurC8T,
                C9T = ValeurC9T,
                C10T = ValeurC10T,
                C11T = ValeurC11T,
                C12T = ValeurC12T,
                C13T = ValeurC13T,
                C14T = ValeurC14T,
                C15T = ValeurC15T,
                C16T = ValeurC16T,
                C1C = ValeurC1C,
                C2C = ValeurC2C,
                C3C = ValeurC3C,
                C4C = ValeurC4C,
                C5C = ValeurC5C,
                C6C = ValeurC6C,
                C7C = ValeurC7C,
                C8C = ValeurC8C,
                C9C = ValeurC9C,
                C10C = ValeurC10C,
                C11C = ValeurC11C,
                C12C = ValeurC12C,
                C13C = ValeurC13C,
                C14C = ValeurC14C,
                C15C = ValeurC15C,
                C16C = ValeurC16C,
                C1R = ValeurC1R,
                C2R = ValeurC2R,
                C3R = ValeurC3R,
                C4R = ValeurC4R,
                C5R = ValeurC5R,
                C6R = ValeurC6R,
                C7R = ValeurC7R,
                C8R = ValeurC8R,
                C9R = ValeurC9R,
                C10R = ValeurC10R,
                C11R = ValeurC11R,
                C12R = ValeurC12R,
                C13R = ValeurC13R,
                C14R = ValeurC14R,
                C15R = ValeurC15R,
                C16R = ValeurC16R,
                C2E = ValeurC2E,
                C3E = ValeurC3E,
                C4E = ValeurC4E,
                C5E = ValeurC5E,
                C6E = ValeurC6E,
                C7E = ValeurC7E,
                C8E = ValeurC8E,
                C9E = ValeurC9E,
                C10E = ValeurC10E,
                C11E = ValeurC11E,
                C12E = ValeurC12E,
                C13E = ValeurC13E,
                C14E = ValeurC14E,
                C15E = ValeurC15E,
                C2A = ValeurC2A,
                C3A = ValeurC3A,
                C4A = ValeurC4A,
                C5A = ValeurC5A,
                C6A = ValeurC6A,
                C7A = ValeurC7A,
                C8A = ValeurC8A,
                C9A = ValeurC9A,
                C10A = ValeurC10A,
                C11A = ValeurC11A,
                C12A = ValeurC12A,
                C13A = ValeurC13A,
                C14A = ValeurC14A,
                C15A = ValeurC15A,
                     CEC = ValeurCEC,
                     CEA = ValeurCEA,
                     CTRAV = ValeurCTRAV,
                     CANNU = ValeurCANNU,
                     CZERO = ValeurCZERO,
                     CS2 = ValeurCS2,
                     CS3 = ValeurCS3,
                     CS4 = ValeurCS4,
                     CS5 = ValeurCS5,
                     CS6 = ValeurCS6,
                     CS7 = ValeurCS7,
                     CS8 = ValeurCS8,
                     CS9 = ValeurCS9,
                     CS10 = ValeurCS10,
                     CS11 = ValeurCS11,
                          CS12 = ValeurCS12,
                          CS13 = ValeurCS13,
                          CS14 = ValeurCS14,
                          CS15 = ValeurCS15,
                          EmplCartesActives = ValeurEmplCartesActives,
                          EmplCartesArchivees = ValeurEmplCartesArchivees,
                          EmplBaseDonnees = ValeurEmplBaseDonnees,
                          EmplPointage = ValeurEmplPointage,
                          EmplEconomiseur = ValeurEmplEconomiseur,
                          EmplCapture = ValeurEmplCapture,
                          DelaiActuCartes = ValeurDelaiActuCartes,
                          DelaiCapture = ValeurDelaiCapture,
                          DelaiEconomiseur = ValeurDelaiEconomiseur
                     };
            // Sérialiser l'objet en JSON
            string json = System.Text.Json.JsonSerializer.Serialize(preferences);
            // Sauvegarder le JSON dans un fichier
            System.IO.File.WriteAllText(PreferencesPath.FilePath, json);
            MessageBox.Show("Préférences sauvegardées avec succès !");
            PreferencesSaved?.Invoke(this, EventArgs.Empty);


        }
    }
}
