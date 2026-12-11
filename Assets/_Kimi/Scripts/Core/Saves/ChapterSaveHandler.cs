using System.IO;
using Unity.Android.Gradle.Manifest;
using Application = UnityEngine.Application;

namespace _Kimi.Scripts.Core.Saves
{
    public static class ChapterSaveHandler
    {
        private const string SaveFileName = "chapter.txt";

        public static int GetCurrentChapter()
        {
            return File.Exists(Application.persistentDataPath + "/" + SaveFileName)
                ? int.Parse(File.ReadAllText(Application.persistentDataPath + "/" + SaveFileName))
                : 0;
        }

        public static void SaveChapterComplete()
        {
            var chapter = GetCurrentChapter() + 1;

            if (!File.Exists(Application.persistentDataPath + "/" + SaveFileName))
                File.Create(Application.persistentDataPath + "/" + SaveFileName).Close();
            File.WriteAllText(Application.persistentDataPath + "/" + SaveFileName, chapter.ToString());
            
        }
    }
}