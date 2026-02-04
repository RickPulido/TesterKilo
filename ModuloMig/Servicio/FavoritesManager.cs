using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ModuloMig.Controlador;
using ModuloMig.Modelo;

namespace ModuloMig.Servicio
{
    /// <summary>
    /// Gestiona los módulos favoritos del usuario.
    /// Guarda los favoritos en un archivo JSON en AppData.
    /// </summary>
    public class FavoritesManager
    {
        private readonly string _favoritesPath;
        private HashSet<string> _favorites;
        private bool _isLoaded = false;

        public FavoritesManager()
        {
            try
            {
                string appData = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "ModuloMig"
                );

                if (!Directory.Exists(appData))
                    Directory.CreateDirectory(appData);

                string userName = !string.IsNullOrEmpty(Session.LogonName)
                    ? Session.LogonName
                    : Environment.UserName;

                userName = SanitizeFileName(userName);

                _favoritesPath = Path.Combine(appData, $"favorites_{userName}.json");

                LoadFavorites();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error inicializando FavoritesManager: {ex.Message}");
                _favorites = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            }
        }

        private string SanitizeFileName(string name)
        {
            if (string.IsNullOrEmpty(name))
                return "default";

            char[] invalid = Path.GetInvalidFileNameChars();
            foreach (char c in invalid)
            {
                name = name.Replace(c, '_');
            }
            return name;
        }

        // Cambiar de private a public:
        public void LoadFavorites(string userName)
        {
            try
            {
                // Actualizar ruta si se proporciona userName
                if (!string.IsNullOrEmpty(userName))
                {
                    userName = SanitizeFileName(userName);
                    string appData = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                        "ModuloMig"
                    );
                    _favoritesPath = Path.Combine(appData, $"favorites_{userName}.json");
                }

                if (File.Exists(_favoritesPath))
                {
                    string json = File.ReadAllText(_favoritesPath);
                    var list = ParseJsonArray(json);
                    _favorites = new HashSet<string>(list, StringComparer.OrdinalIgnoreCase);
                }
                else
                {
                    _favorites = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                }

                _isLoaded = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error cargando favoritos: {ex.Message}");
                _favorites = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            }
        }

        private void SaveFavorites()
        {
            try
            {
                string json = ToJsonArray(_favorites);
                File.WriteAllText(_favoritesPath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error guardando favoritos: {ex.Message}");
            }
        }

        private List<string> ParseJsonArray(string json)
        {
            var result = new List<string>();

            if (string.IsNullOrWhiteSpace(json))
                return result;

            json = json.Trim();
            if (json.StartsWith("[")) json = json.Substring(1);
            if (json.EndsWith("]")) json = json.Substring(0, json.Length - 1);

            var items = json.Split(',');
            foreach (var item in items)
            {
                string cleaned = item.Trim().Trim('"');
                if (!string.IsNullOrWhiteSpace(cleaned))
                {
                    result.Add(cleaned);
                }
            }

            return result;
        }

        private string ToJsonArray(IEnumerable<string> items)
        {
            var quoted = items.Select(s => $"\"{s}\"");
            return "[\n  " + string.Join(",\n  ", quoted) + "\n]";
        }

        public bool IsFavorite(string buttonName)
        {
            if (string.IsNullOrEmpty(buttonName))
                return false;

            return _favorites.Contains(buttonName);
        }

        public void AddFavorite(string buttonName)
        {
            if (string.IsNullOrEmpty(buttonName))
                return;

            if (_favorites.Add(buttonName))
            {
                SaveFavorites();
            }
        }

        public void RemoveFavorite(string buttonName)
        {
            if (string.IsNullOrEmpty(buttonName))
                return;

            if (_favorites.Remove(buttonName))
            {
                SaveFavorites();
            }
        }

        public void ToggleFavorite(string buttonName)
        {
            if (string.IsNullOrEmpty(buttonName))
                return;

            if (IsFavorite(buttonName))
                RemoveFavorite(buttonName);
            else
                AddFavorite(buttonName);
        }

        public IEnumerable<string> GetFavorites()
        {
            return _favorites.ToList();
        }

        public int Count => _favorites.Count;

        public void ClearAll()
        {
            _favorites.Clear();
            SaveFavorites();
        }
    }
}
