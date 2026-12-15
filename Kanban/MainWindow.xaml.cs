using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Text.Json;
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
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 


    public partial class MainWindow : Window
    {
        private EconomiseurController? economiseur;
        public IEnumerable<int> StandardColumnRows { get; } = Enumerable.Range(1, 20);

        private List<RowItem> BuildColumnRows(int rowCount, int separatorRow1, string separatorColor1, string separatorText1, 
                                                              int separatorRow2, string separatorColor2, string separatorText2,
                                                              string columnTitle, string columnColor)
        {
            var items = new List<RowItem>();

            // Ajoute le séparateur de titre en première ligne
            if (!string.IsNullOrEmpty(columnTitle) && !string.IsNullOrEmpty(columnColor))
            {
                items.Add(new RowItem(columnColor, columnTitle));
            }

            // Ajoute les lignes normales et les séparateurs
            for (int i = 1; i <= rowCount; i++)
            {
                // Vérifier le premier séparateur (EN ATTENTE)
                if (i == separatorRow1 && !string.IsNullOrEmpty(separatorColor1) && !string.IsNullOrEmpty(separatorText1))
                {
                    items.Add(new RowItem(separatorColor1, separatorText1));
                }
                // Vérifier le deuxième séparateur (EN COURS)
                else if (i == separatorRow2 && !string.IsNullOrEmpty(separatorColor2) && !string.IsNullOrEmpty(separatorText2))
                {
                    items.Add(new RowItem(separatorColor2, separatorText2));
                }
                else
                {
                    items.Add(new RowItem(i));
                }
            }

            return items;
        }

        public MainWindow()
        {
            try
            {
                InitializeComponent();

                // Charge les préférences depuis le fichier JSON
                var preferences = new Preferences();

                if (System.IO.File.Exists(PreferencesPath.FilePath))
                {
                    string json = System.IO.File.ReadAllText(PreferencesPath.FilePath);
                    var prefs = System.Text.Json.JsonSerializer.Deserialize<Preferences>(json);
                    if (prefs != null)
                    {
                        preferences = prefs;

                        // Charge les données dans la classe statique PreferencesData
                        PreferencesData.C1T = preferences.C1T;
                        PreferencesData.C2T = preferences.C2T;
                        PreferencesData.C3T = preferences.C3T;
                        PreferencesData.C4T = preferences.C4T;
                        PreferencesData.C5T = preferences.C5T;
                        PreferencesData.C6T = preferences.C6T;
                        PreferencesData.C7T = preferences.C7T;
                        PreferencesData.C8T = preferences.C8T;
                        PreferencesData.C9T = preferences.C9T;
                        PreferencesData.C10T = preferences.C10T;
                        PreferencesData.C11T = preferences.C11T;
                        PreferencesData.C12T = preferences.C12T;
                        PreferencesData.C13T = preferences.C13T;
                        PreferencesData.C14T = preferences.C14T;
                        PreferencesData.C15T = preferences.C15T;
                        PreferencesData.C16T = preferences.C16T;
                        PreferencesData.C1C = preferences.C1C;
                        PreferencesData.C2C = preferences.C2C;
                        PreferencesData.C3C = preferences.C3C;
                        PreferencesData.C4C = preferences.C4C;
                        PreferencesData.C5C = preferences.C5C;
                        PreferencesData.C6C = preferences.C6C;
                        PreferencesData.C7C = preferences.C7C;
                        PreferencesData.C8C = preferences.C8C;
                        PreferencesData.C9C = preferences.C9C;
                        PreferencesData.C10C = preferences.C10C;
                        PreferencesData.C11C = preferences.C11C;
                        PreferencesData.C12C = preferences.C12C;
                        PreferencesData.C13C = preferences.C13C;
                        PreferencesData.C14C = preferences.C14C;
                        PreferencesData.C15C = preferences.C15C;
                        PreferencesData.C16C = preferences.C16C;
                        PreferencesData.C1R = preferences.C1R;
                        PreferencesData.C2R = preferences.C2R;
                        PreferencesData.C3R = preferences.C3R;
                        PreferencesData.C4R = preferences.C4R;
                        PreferencesData.C5R = preferences.C5R;
                        PreferencesData.C6R = preferences.C6R;
                        PreferencesData.C7R = preferences.C7R;
                        PreferencesData.C8R = preferences.C8R;
                        PreferencesData.C9R = preferences.C9R;
                        PreferencesData.C10R = preferences.C10R;
                        PreferencesData.C11R = preferences.C11R;
                        PreferencesData.C12R = preferences.C12R;
                        PreferencesData.C13R = preferences.C13R;
                        PreferencesData.C14R = preferences.C14R;
                        PreferencesData.C15R = preferences.C15R;
                        PreferencesData.C16R = preferences.C16R;
                        PreferencesData.C2E = preferences.C2E;
                        PreferencesData.C3E = preferences.C3E;
                        PreferencesData.C4E = preferences.C4E;
                        PreferencesData.C5E = preferences.C5E;
                        PreferencesData.C6E = preferences.C6E;
                        PreferencesData.C7E = preferences.C7E;
                        PreferencesData.C8E = preferences.C8E;
                        PreferencesData.C9E = preferences.C9E;
                        PreferencesData.C10E = preferences.C10E;
                        PreferencesData.C11E = preferences.C11E;
                        PreferencesData.C12E = preferences.C12E;
                        PreferencesData.C13E = preferences.C13E;
                        PreferencesData.C14E = preferences.C14E;
                        PreferencesData.C15E = preferences.C15E;
                        PreferencesData.C2A = preferences.C2A;
                        PreferencesData.C3A = preferences.C3A;
                        PreferencesData.C4A = preferences.C4A;
                        PreferencesData.C5A = preferences.C5A;
                        PreferencesData.C6A = preferences.C6A;
                        PreferencesData.C7A = preferences.C7A;
                        PreferencesData.C8A = preferences.C8A;
                        PreferencesData.C9A = preferences.C9A;
                        PreferencesData.C10A = preferences.C10A;
                        PreferencesData.C11A = preferences.C11A;
                        PreferencesData.C12A = preferences.C12A;
                        PreferencesData.C13A = preferences.C13A;
                        PreferencesData.C14A = preferences.C14A;
                        PreferencesData.C15A = preferences.C15A;
                                PreferencesData.CEC = preferences.CEC;
                                PreferencesData.CEA = preferences.CEA;
                                PreferencesData.CTRAV = preferences.CTRAV;
                                PreferencesData.CANNU = preferences.CANNU;
                                PreferencesData.CZERO = preferences.CZERO;
                                PreferencesData.CS2 = preferences.CS2;
                                PreferencesData.CS3 = preferences.CS3;
                                PreferencesData.CS4 = preferences.CS4;
                                PreferencesData.CS5 = preferences.CS5;
                                PreferencesData.CS6 = preferences.CS6;
                                PreferencesData.CS7 = preferences.CS7;
                                PreferencesData.CS8 = preferences.CS8;
                                PreferencesData.CS9 = preferences.CS9;
                                PreferencesData.CS10 = preferences.CS10;
                                PreferencesData.CS11 = preferences.CS11;
                                PreferencesData.CS12 = preferences.CS12;
                                        PreferencesData.CS13 = preferences.CS13;
                                        PreferencesData.CS14 = preferences.CS14;
                                        PreferencesData.CS15 = preferences.CS15;
                                        PreferencesData.EmplCartesActives = preferences.EmplCartesActives;
                                        PreferencesData.EmplCartesArchivees = preferences.EmplCartesArchivees;
                                        PreferencesData.EmplBaseDonnees = preferences.EmplBaseDonnees;
                                        PreferencesData.EmplPointage = preferences.EmplPointage;
                                        PreferencesData.EmplEconomiseur = preferences.EmplEconomiseur;
                                        PreferencesData.EmplCapture = preferences.EmplCapture;
                                        PreferencesData.DelaiActuCartes = preferences.DelaiActuCartes;
                                        PreferencesData.DelaiCapture = preferences.DelaiCapture;
                                        PreferencesData.DelaiEconomiseur = preferences.DelaiEconomiseur;
                                    }
                                }

                // Colonne 1 : 200 lignes avec séparateur de titre uniquement
                Column1Rows.ItemsSource = BuildColumnRows(200, 0, "", "", 0, "", "", preferences.C1T ?? "", preferences.C1C ?? "");

                // Colonnes 2 à 15 : avec séparateur "EN ATTENTE" à CxA et "EN COURS" à CxE
                bool showC2Sep = preferences.CS2 ?? true;
                Column2Rows.ItemsSource = BuildColumnRows(20, 
                    showC2Sep ? (int.TryParse(preferences.C2A, out int c2a) ? c2a : 0) : 0, showC2Sep ? preferences.CEA ?? "" : "", showC2Sep ? "EN ATTENTE" : "",
                    showC2Sep ? (int.TryParse(preferences.C2E, out int c2e) ? c2e : 0) : 0, showC2Sep ? preferences.CEC ?? "" : "", showC2Sep ? "EN COURS" : "",
                    preferences.C2T ?? "", preferences.C2C ?? "");

                bool showC3Sep = preferences.CS3 ?? true;
                Column3Rows.ItemsSource = BuildColumnRows(20,
                    showC3Sep ? (int.TryParse(preferences.C3A, out int c3a) ? c3a : 0) : 0, showC3Sep ? preferences.CEA ?? "" : "", showC3Sep ? "EN ATTENTE" : "",
                    showC3Sep ? (int.TryParse(preferences.C3E, out int c3e) ? c3e : 0) : 0, showC3Sep ? preferences.CEC ?? "" : "", showC3Sep ? "EN COURS" : "",
                    preferences.C3T ?? "", preferences.C3C ?? "");

                bool showC4Sep = preferences.CS4 ?? true;
                Column4Rows.ItemsSource = BuildColumnRows(20,
                    showC4Sep ? (int.TryParse(preferences.C4A, out int c4a) ? c4a : 0) : 0, showC4Sep ? preferences.CEA ?? "" : "", showC4Sep ? "EN ATTENTE" : "",
                    showC4Sep ? (int.TryParse(preferences.C4E, out int c4e) ? c4e : 0) : 0, showC4Sep ? preferences.CEC ?? "" : "", showC4Sep ? "EN COURS" : "",
                    preferences.C4T ?? "", preferences.C4C ?? "");

                bool showC5Sep = preferences.CS5 ?? true;
                Column5Rows.ItemsSource = BuildColumnRows(20,
                    showC5Sep ? (int.TryParse(preferences.C5A, out int c5a) ? c5a : 0) : 0, showC5Sep ? preferences.CEA ?? "" : "", showC5Sep ? "EN ATTENTE" : "",
                    showC5Sep ? (int.TryParse(preferences.C5E, out int c5e) ? c5e : 0) : 0, showC5Sep ? preferences.CEC ?? "" : "", showC5Sep ? "EN COURS" : "",
                    preferences.C5T ?? "", preferences.C5C ?? "");

                bool showC6Sep = preferences.CS6 ?? true;
                Column6Rows.ItemsSource = BuildColumnRows(20,
                    showC6Sep ? (int.TryParse(preferences.C6A, out int c6a) ? c6a : 0) : 0, showC6Sep ? preferences.CEA ?? "" : "", showC6Sep ? "EN ATTENTE" : "",
                    showC6Sep ? (int.TryParse(preferences.C6E, out int c6e) ? c6e : 0) : 0, showC6Sep ? preferences.CEC ?? "" : "", showC6Sep ? "EN COURS" : "",
                    preferences.C6T ?? "", preferences.C6C ?? "");

                bool showC7Sep = preferences.CS7 ?? true;
                Column7Rows.ItemsSource = BuildColumnRows(20,
                    showC7Sep ? (int.TryParse(preferences.C7A, out int c7a) ? c7a : 0) : 0, showC7Sep ? preferences.CEA ?? "" : "", showC7Sep ? "EN ATTENTE" : "",
                    showC7Sep ? (int.TryParse(preferences.C7E, out int c7e) ? c7e : 0) : 0, showC7Sep ? preferences.CEC ?? "" : "", showC7Sep ? "EN COURS" : "",
                    preferences.C7T ?? "", preferences.C7C ?? "");

                bool showC8Sep = preferences.CS8 ?? true;
                Column8Rows.ItemsSource = BuildColumnRows(20,
                    showC8Sep ? (int.TryParse(preferences.C8A, out int c8a) ? c8a : 0) : 0, showC8Sep ? preferences.CEA ?? "" : "", showC8Sep ? "EN ATTENTE" : "",
                    showC8Sep ? (int.TryParse(preferences.C8E, out int c8e) ? c8e : 0) : 0, showC8Sep ? preferences.CEC ?? "" : "", showC8Sep ? "EN COURS" : "",
                    preferences.C8T ?? "", preferences.C8C ?? "");

                bool showC9Sep = preferences.CS9 ?? true;
                Column9Rows.ItemsSource = BuildColumnRows(20,
                    showC9Sep ? (int.TryParse(preferences.C9A, out int c9a) ? c9a : 0) : 0, showC9Sep ? preferences.CEA ?? "" : "", showC9Sep ? "EN ATTENTE" : "",
                    showC9Sep ? (int.TryParse(preferences.C9E, out int c9e) ? c9e : 0) : 0, showC9Sep ? preferences.CEC ?? "" : "", showC9Sep ? "EN COURS" : "",
                    preferences.C9T ?? "", preferences.C9C ?? "");

                bool showC10Sep = preferences.CS10 ?? true;
                Column10Rows.ItemsSource = BuildColumnRows(20,
                    showC10Sep ? (int.TryParse(preferences.C10A, out int c10a) ? c10a : 0) : 0, showC10Sep ? preferences.CEA ?? "" : "", showC10Sep ? "EN ATTENTE" : "",
                    showC10Sep ? (int.TryParse(preferences.C10E, out int c10e) ? c10e : 0) : 0, showC10Sep ? preferences.CEC ?? "" : "", showC10Sep ? "EN COURS" : "",
                    preferences.C10T ?? "", preferences.C10C ?? "");

                bool showC11Sep = preferences.CS11 ?? true;
                Column11Rows.ItemsSource = BuildColumnRows(20,
                    showC11Sep ? (int.TryParse(preferences.C11A, out int c11a) ? c11a : 0) : 0, showC11Sep ? preferences.CEA ?? "" : "", showC11Sep ? "EN ATTENTE" : "",
                    showC11Sep ? (int.TryParse(preferences.C11E, out int c11e) ? c11e : 0) : 0, showC11Sep ? preferences.CEC ?? "" : "", showC11Sep ? "EN COURS" : "",
                    preferences.C11T ?? "", preferences.C11C ?? "");

                bool showC12Sep = preferences.CS12 ?? true;
                Column12Rows.ItemsSource = BuildColumnRows(20,
                    showC12Sep ? (int.TryParse(preferences.C12A, out int c12a) ? c12a : 0) : 0, showC12Sep ? preferences.CEA ?? "" : "", showC12Sep ? "EN ATTENTE" : "",
                    showC12Sep ? (int.TryParse(preferences.C12E, out int c12e) ? c12e : 0) : 0, showC12Sep ? preferences.CEC ?? "" : "", showC12Sep ? "EN COURS" : "",
                    preferences.C12T ?? "", preferences.C12C ?? "");

                bool showC13Sep = preferences.CS13 ?? true;
                Column13Rows.ItemsSource = BuildColumnRows(20,
                    showC13Sep ? (int.TryParse(preferences.C13A, out int c13a) ? c13a : 0) : 0, showC13Sep ? preferences.CEA ?? "" : "", showC13Sep ? "EN ATTENTE" : "",
                    showC13Sep ? (int.TryParse(preferences.C13E, out int c13e) ? c13e : 0) : 0, showC13Sep ? preferences.CEC ?? "" : "", showC13Sep ? "EN COURS" : "",
                    preferences.C13T ?? "", preferences.C13C ?? "");

                bool showC14Sep = preferences.CS14 ?? true;
                Column14Rows.ItemsSource = BuildColumnRows(20,
                    showC14Sep ? (int.TryParse(preferences.C14A, out int c14a) ? c14a : 0) : 0, showC14Sep ? preferences.CEA ?? "" : "", showC14Sep ? "EN ATTENTE" : "",
                    showC14Sep ? (int.TryParse(preferences.C14E, out int c14e) ? c14e : 0) : 0, showC14Sep ? preferences.CEC ?? "" : "", showC14Sep ? "EN COURS" : "",
                    preferences.C14T ?? "", preferences.C14C ?? "");

                bool showC15Sep = preferences.CS15 ?? true;
                Column15Rows.ItemsSource = BuildColumnRows(20,
                    showC15Sep ? (int.TryParse(preferences.C15A, out int c15a) ? c15a : 0) : 0, showC15Sep ? preferences.CEA ?? "" : "", showC15Sep ? "EN ATTENTE" : "",
                    showC15Sep ? (int.TryParse(preferences.C15E, out int c15e) ? c15e : 0) : 0, showC15Sep ? preferences.CEC ?? "" : "", showC15Sep ? "EN COURS" : "",
                    preferences.C15T ?? "", preferences.C15C ?? "");
    
                // Colonne 16 : sans séparateur "EN COURS"
                Column16Rows.ItemsSource = BuildColumnRows(20, 0, "", "", 0, "", "", preferences.C16T ?? "", preferences.C16C ?? "");
                economiseur = new EconomiseurController(this);
                Loaded += (_, _) => economiseur.ReloadPreferences();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur dans MainWindow: {ex}");
                MessageBox.Show($"Erreur: {ex.Message}\n\n{ex.StackTrace}");
                throw;
            }
        }


        // - 1 - Affiche la fenêtre des préférences
        private void AffichePreferences(object sender, RoutedEventArgs e)
        {
            PagePreferences preferencesWindow = new PagePreferences();
            preferencesWindow.PreferencesSaved += (_, _) => economiseur?.ReloadPreferences();
            preferencesWindow.Show();

        }

        private void TesterEconomiseur_Click(object sender, RoutedEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() => economiseur?.Test()), System.Windows.Threading.DispatcherPriority.Background);
        }

        // - 2 - Affiche la fenêtre "A propos"
        private void AfficheApropos(object sender, RoutedEventArgs e)
        {
            PageApropos aproposWindow = new PageApropos();
            aproposWindow.Show();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            //Affiche la PagePointage
            PagePointage pointageWindow = new PagePointage();
            pointageWindow.Show();
        }

        // Génère une capture PDF A2 du tableau dans le répertoire EmplCapture
        private void CapturePdf_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Relit le fichier pour tenir compte d'une sauvegarde récente des préférences
                string? repertoire = PreferencesData.EmplCapture;
                if (File.Exists(PreferencesPath.FilePath))
                {
                    var prefs = JsonSerializer.Deserialize<Preferences>(File.ReadAllText(PreferencesPath.FilePath));
                    repertoire = prefs?.EmplCapture;
                }

                string chemin = Kanban.CapturePdf.Generer(Colonne1, repertoire);
                MessageBox.Show("Capture enregistrée :\n" + chemin, "Capture PDF");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Échec de la capture PDF :\n" + ex.Message, "Capture PDF", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}