using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace _Kimi.Scripts.Core.Dialogue
{
    public class ChapterDialogueManager
    {
        private readonly string ResourceFolder = Application.dataPath + "/Resources/Dialogues/";
        private List<string> lines;

        public void LoadChapter(int chapterNumber)
        {
            this.lines = new List<string>(
                File.ReadAllLines(ResourceFolder + chapterNumber + "/dialogue")
            );
        }

        public string GetNextLine()
        {
            if (this.lines.Count == 0) return "";
            else
            {
                var line = this.lines[0];
                this.lines.Remove(line);
                return line;
            }
        }

        public bool IsChapterOver()
        {
            return this.lines.Count == 0;
        }
    }
}