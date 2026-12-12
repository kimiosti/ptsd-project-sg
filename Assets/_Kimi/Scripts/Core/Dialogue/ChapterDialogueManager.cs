using System.Collections.Generic;
using UnityEngine;

namespace _Kimi.Scripts.Core.Dialogue
{
    public class ChapterDialogueManager
    {
        private readonly string ResourceFolder = "Dialogues/";
        private List<string> lines;

        public int LoadChapter(int chapterNumber)
        {
            var asset = Resources.Load<TextAsset>(ResourceFolder + chapterNumber + "/dialogue");

            if (asset != null)
            {
                this.lines = new List<string>(
                    asset.text.Split("\n")
                );
                return 0;
            } else return 1;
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