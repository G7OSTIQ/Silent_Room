using System.IO;
using UnityEngine;

namespace Game.Scripts.UI.score
{
    public static class SaveSystem
    {
        private static string FilePath => Path.Combine(Application.persistentDataPath, "save.json"); // the path to save in unity safe save folder
        
        public static void Save(SaveuserData data) //converts into a JSON text and write to the file
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(FilePath, json);

            // where it's saved Debug.Log("Saved to: " + FilePath); // show shows where the file is
        }
        
        public static SaveuserData Load()
        {
            if (!File.Exists(FilePath)) //if file does not exists starts an empty data
                return new SaveuserData();

            string json = File.ReadAllText(FilePath);
            return JsonUtility.FromJson<SaveuserData>(json);
        }
    }
}