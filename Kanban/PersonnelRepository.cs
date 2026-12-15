using System;
using System.Collections.Generic;
using System.Data.Odbc;
using System.IO;
using System.Text.Json;

namespace Kanban
{
    internal static class PersonnelRepository
    {
        public static IReadOnlyList<string> LoadNames()
        {
            string json = File.ReadAllText(PreferencesPath.FilePath);
            var preferences = JsonSerializer.Deserialize<Preferences>(json)
                ?? throw new InvalidOperationException("Le fichier de préférences est vide ou invalide.");
            string? databasePath = preferences.EmplPointage;
            if (string.IsNullOrWhiteSpace(databasePath))
                throw new InvalidOperationException("Le chemin de la base de pointage n'est pas renseigné dans les préférences.");

            databasePath = Path.GetFullPath(databasePath, AppContext.BaseDirectory);
            if (!File.Exists(databasePath))
                throw new FileNotFoundException("La base de pointage est introuvable.", databasePath);

            var connectionString = new OdbcConnectionStringBuilder
            {
                Driver = "Microsoft Access Driver (*.mdb, *.accdb)"
            };
            connectionString["DBQ"] = databasePath;

            using var connection = new OdbcConnection(connectionString.ConnectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT [Nom] FROM [Personnel] ORDER BY [N°]";
            using var reader = command.ExecuteReader();
            var names = new List<string>();
            while (reader.Read())
            {
                if (!reader.IsDBNull(0))
                {
                    string name = reader.GetString(0).Trim();
                    if (name.Length > 0)
                        names.Add(name);
                }
            }
            return names;
        }
    }
}
