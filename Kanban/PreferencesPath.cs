using System;
using System.IO;

namespace Kanban
{
    internal static class PreferencesPath
    {
        public static string FilePath { get; } = Path.Combine(AppContext.BaseDirectory, "preferences.json");
    }
}
