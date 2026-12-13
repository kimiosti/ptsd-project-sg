using UnityEngine;

namespace _Kimi.Assets.Scripts.Core.CardGame.Audio
{
    public static class CardSoundPlayer
    {
        private static readonly System.Random _generator = new();

        public static void PlayRandomCardPlayedSound(AudioSource source)
        {
            var clip = Resources.Load<AudioClip>("Audio/Cards/playsound" + (_generator.Next() % 8));
            if (clip != null)
            {
                source.clip = clip;
                source.Play();
            }
        }
    }
}