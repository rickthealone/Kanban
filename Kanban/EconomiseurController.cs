using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Threading;

namespace Kanban
{
    internal sealed class EconomiseurController
    {
        private readonly Window owner;
        private readonly DispatcherTimer timer;
        private TimeSpan delay;
        private string directory = string.Empty;
        private EconomiseurWindow? screensaver;

        public EconomiseurController(Window owner)
        {
            this.owner = owner;
            timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            timer.Tick += CheckIdle;
            owner.Closed += (_, _) =>
            {
                timer.Stop();
                screensaver?.Close();
            };
        }

        public void ReloadPreferences()
        {
            timer.Stop();
            try
            {
                if (!File.Exists(PreferencesPath.FilePath))
                    return;

                var preferences = JsonSerializer.Deserialize<Preferences>(File.ReadAllText(PreferencesPath.FilePath))
                    ?? throw new InvalidOperationException("Le fichier de préférences est vide ou invalide.");
                string? location = preferences.EmplEconomiseur;
                string? minutes = preferences.DelaiEconomiseur;
                if (string.IsNullOrWhiteSpace(location) && string.IsNullOrWhiteSpace(minutes))
                    return;
                if (!int.TryParse(minutes, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
                    || value <= 0 || value > uint.MaxValue / 60000)
                    throw new InvalidOperationException("Le délai de l'économiseur doit être un nombre entier positif de minutes.");

                directory = ResolveDirectory(location);
                delay = TimeSpan.FromMinutes(value);
                timer.Start();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException
                or InvalidOperationException or ArgumentException or NotSupportedException)
            {
                ShowError(ex);
            }
        }

        public void Test()
        {
            if (screensaver != null)
                return;

            try
            {
                var preferences = JsonSerializer.Deserialize<Preferences>(File.ReadAllText(PreferencesPath.FilePath))
                    ?? throw new InvalidOperationException("Le fichier de préférences est vide ou invalide.");
                Start(ResolveDirectory(preferences.EmplEconomiseur), stopTimerOnError: false);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException
                or InvalidOperationException or ArgumentException or NotSupportedException)
            {
                ShowError(ex);
            }
        }

        private static string ResolveDirectory(string? location)
        {
            if (string.IsNullOrWhiteSpace(location))
                throw new InvalidOperationException("Renseignez l'emplacement de l'économiseur dans les préférences.");
            string path = Path.GetFullPath(location, AppContext.BaseDirectory);
            if (!Directory.Exists(path))
                throw new DirectoryNotFoundException($"Le répertoire de l'économiseur est introuvable : {path}");
            return path;
        }

        private void CheckIdle(object? sender, EventArgs e)
        {
            if (screensaver != null)
                return;

            var input = new LastInputInfo { Size = (uint)Marshal.SizeOf<LastInputInfo>() };
            if (!GetLastInputInfo(ref input))
            {
                timer.Stop();
                ShowError(new Win32Exception(Marshal.GetLastWin32Error()));
                return;
            }
            uint idleMilliseconds = unchecked((uint)Environment.TickCount - input.Time);
            if (idleMilliseconds < delay.TotalMilliseconds)
                return;

            Start(directory, stopTimerOnError: true);
        }

        private void Start(string imageDirectory, bool stopTimerOnError)
        {
            try
            {
                screensaver = new EconomiseurWindow(imageDirectory) { Owner = owner };
                screensaver.Failed += (_, exception) =>
                {
                    if (stopTimerOnError)
                        timer.Stop();
                    ShowError(exception);
                };
                screensaver.Closed += (_, _) => screensaver = null;
                screensaver.Show();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException
                or ArgumentException or NotSupportedException or FileFormatException or System.Runtime.InteropServices.COMException)
            {
                screensaver = null;
                if (stopTimerOnError)
                    timer.Stop();
                ShowError(ex);
            }
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(owner, $"Impossible de démarrer ou d'utiliser l'économiseur :\n{ex.Message}",
                "Économiseur", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct LastInputInfo
        {
            public uint Size;
            public uint Time;
        }

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetLastInputInfo(ref LastInputInfo input);
    }
}
