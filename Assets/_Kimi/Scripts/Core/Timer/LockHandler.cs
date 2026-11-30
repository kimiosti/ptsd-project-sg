using System;
using System.IO;
using UnityEngine;

namespace _Kimi.Scripts.Core.Timer
{
    public static class LockHandler
    {
        private const string ReferenceFileName = "lock_time.txt";
        private static readonly TimeSpan LockDuration = new TimeSpan(0, 3, 0); // TODO - modify to fix right time suspension amount

        public static void SetLockTime()
        {
            if (!File.Exists(Application.persistentDataPath + "/" + ReferenceFileName))
            {
                //Directory.CreateDirectory(Path.GetDirectoryName(ReferenceFileDirectory) ?? string.Empty);
                File.Create(Application.persistentDataPath + "/" + ReferenceFileName).Close();
            }
            var lockTime = DateTime.Now;
            File.WriteAllText
            (
                Application.persistentDataPath + "/" + ReferenceFileName,
                lockTime.ToString("yyyy-MM-dd HH:mm:ss")
            );
        }

        public static bool CheckGameLocked()
        {
            if (!File.Exists(Application.persistentDataPath + "/" + ReferenceFileName)) return false;
            var now = DateTime.Now;
            var timeSinceLock = now.Subtract
            (
                DateTime.Parse(File.ReadAllText(Application.persistentDataPath + "/" + ReferenceFileName))
            );
            return timeSinceLock < LockDuration;
        }

        public static TimeSpan GetTimeLeft()
        {
            var timeSinceLock = DateTime.Now.Subtract
            (
                DateTime.Parse(File.ReadAllText(Application.persistentDataPath + "/" + ReferenceFileName))
            );
            return LockDuration.Subtract(timeSinceLock);
        }
    }
}