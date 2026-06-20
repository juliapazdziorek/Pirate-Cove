using System.IO;
using System.Xml.Serialization;
using UnityEngine;
using EventSystems;
using System.Collections;
namespace SaveSystem

{
    public static class SimpleSaveSystem
    {
        public static void SaveXML()
        {
            string fileName = GameController.Instance.fileName;
            XmlSerializer serializer = new XmlSerializer(typeof(SaveData));
            FileStream stream = new FileStream(Application.dataPath + $"/../{fileName}.xml", FileMode.Create);
            SaveData data = new SaveData();
            GameEventSystem.SaveGame(data);
            serializer.Serialize(stream, data);
            stream.Close();
        }

        public static void LoadXML()
        {
            string fileName = GameController.Instance.fileName;
            XmlSerializer serializer = new XmlSerializer(typeof(SaveData));
            using (FileStream stream = new FileStream(Application.dataPath + $"/../{fileName}.xml", FileMode.Open))
            {
                SaveData data = serializer.Deserialize(stream) as SaveData;
                GameController.Instance.StartCoroutine(LoadAfterSceneClear(data));
            }
        }

        private static IEnumerator LoadAfterSceneClear(SaveData data)
        {
            yield return new WaitForEndOfFrame();
            GameEventSystem.LoadGame(data);
        }
    }
}