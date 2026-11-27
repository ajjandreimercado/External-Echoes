using System.IO;
using UnityEngine;

namespace EternalEchoes.SaveSystem
{
    /// <summary>
    /// Local offline JSON storage with atomic write-then-replace semantics.
    /// </summary>
    public class JsonSaveStorage
    {
        private readonly string _filePath;

        public string FilePath => _filePath;

        public JsonSaveStorage(string filePath = null)
        {
            _filePath = string.IsNullOrEmpty(filePath)
                ? Path.Combine(Application.persistentDataPath, "eternal_echoes_save.json")
                : filePath;
        }

        public bool Exists() => File.Exists(_filePath);

        public void Save(PersistentSaveData data)
        {
            if (data == null) return;

            string dir = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            string json = JsonUtility.ToJson(data, prettyPrint: true);
            string tempPath = _filePath + ".tmp";

            File.WriteAllText(tempPath, json);
            if (File.Exists(_filePath)) File.Delete(_filePath);
            File.Move(tempPath, _filePath);
        }

        public PersistentSaveData Load()
        {
            if (!File.Exists(_filePath)) return new PersistentSaveData();

            string json = File.ReadAllText(_filePath);
            if (string.IsNullOrWhiteSpace(json)) return new PersistentSaveData();

            var loaded = JsonUtility.FromJson<PersistentSaveData>(json);
            return loaded ?? new PersistentSaveData();
        }

        public void Delete()
        {
            if (File.Exists(_filePath)) File.Delete(_filePath);
            string tempPath = _filePath + ".tmp";
            if (File.Exists(tempPath)) File.Delete(tempPath);
        }
    }
}
