using _Kimi.Scripts.Gameplay.CardGame;
using _Kimi.Scripts.UI.CardGame;
using UnityEngine;

namespace _Kimi.Scripts.Core.CardGame
{
    public class PlayerHandController: HandController
    {
        public void Awake()
        {
            this.isPlayer = true;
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
                    isSelected ? 15 : -15,
                    0
                );    
            }
        }
    }
}