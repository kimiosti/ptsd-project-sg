using _Kimi.Assets.Scripts.Core.CardGame.Audio;
using _Kimi.Scripts.Gameplay.CardGame;
using _Kimi.Scripts.UI.CardGame;
using UnityEngine;

namespace _Kimi.Scripts.Core.CardGame
{
    public class PlayerHandController: HandController
    {
        private const float SHIFT_AMOUNT = 0.06f;

        private void Awake()
        {
            this.CardAudioSource = this.handContainer.GetComponent<AudioSource>();
        }

        public override void SwapCards(CardData tableCard, CardData handCard)
        {
            this.selected.Clear();
            base.SwapCards(tableCard, handCard);
        }

        public override void ToggleSelect(CardData card)
        {
            base.ToggleSelect(card);
            this.ToggleSelectView(card, this.selected.Contains(card));
        }

        private void ToggleSelectView(CardData card, bool isSelected)
        {
            CardView cardView = null;

            foreach (var entry in this.tableCovered)
            {
                if (entry.Value == card) cardView = entry.Key;
            }

            foreach (var entry in this.tableOpen)
            {
                if (entry.Value == card) cardView = entry.Key;
            }

            foreach (var entry in this.hand)
            {
                if (entry.Value == card) cardView = entry.Key;
            }

            if (cardView != null)
            {
                cardView.transform.position = cardView.transform.position + new Vector3(
                    0,
                    isSelected ? SHIFT_AMOUNT : -SHIFT_AMOUNT,
                    0
                );
                CardSoundPlayer.PlayRandomCardPlayedSound(this.CardAudioSource);
            }
        }
    }
}