using System;
using System.Collections.Generic;
using _Kimi.Scripts.Gameplay.CardGame;
using _Kimi.Scripts.UI.CardGame;
using UnityEngine;

namespace _Kimi.Scripts.Core.CardGame
{
    public abstract class HandController: MonoBehaviour
    {
        public event Action<FieldType, CardData> OnCardClicked;
        public event Action OnGameStalling;
        public int handSize;
        public int openCards;
        public int coveredCards;
        public AudioSource CardAudioSource { get; protected set; }
        public readonly List<CardData> selected = new();
        [SerializeField] private bool isPlayer;
        [SerializeField] protected GameObject cardPrefab;
        [SerializeField] protected GameObject[] tableCards = new GameObject[3];
        [SerializeField] protected GameObject handContainer;
        protected readonly Dictionary<CardView, CardData> tableCovered = new();
        protected readonly Dictionary<CardView, CardData> tableOpen = new();
        protected readonly Dictionary<CardView, CardData> hand = new();

        public void Deal(FieldType field, CardData card)
        {
            var container = field switch
            {
                FieldType.TableCovered => tableCards[tableCovered.Count],
                FieldType.TableOpen => tableCards[tableOpen.Count],
                _ => handContainer
            };

            this.AddTo(container, field, card);
            this.handSize = this.hand.Count;
            this.openCards = this.tableOpen.Count;
            this.coveredCards = this.tableCovered.Count;
        }

        public virtual void SwapCards(CardData tableCard, CardData handCard)
        {
            CardView handCardView = null;
            CardView tableCardView = null;

            foreach (var entry in this.hand)
            {
                if (entry.Value == handCard) handCardView = entry.Key;
            }

            foreach (var entry in this.tableOpen)
            {
                if (entry.Value == tableCard) tableCardView = entry.Key;
            }

            foreach(var elem in this.handContainer.GetComponentsInChildren<CardView>())
            {
                if (handCardView != null && elem == handCardView)
                {
                    this.hand.Remove(handCardView);
                    elem.gameObject.SetActive(false);
                    this.AddTo(handContainer, FieldType.Hand, tableCard);
                }
            }

            foreach (var tableCardContainer in tableCards)
            {
                foreach (var elem in tableCardContainer.GetComponentsInChildren<CardView>())
                {
                    if (tableCardView != null && elem == tableCardView)
                    {
                        this.tableOpen.Remove(tableCardView);
                        elem.gameObject.SetActive(false);
                        this.AddTo(tableCardContainer, FieldType.TableOpen, handCard);
                    }
                }
            }
        }

        public virtual void ToggleSelect(CardData card)
        {
            if (this.selected.Contains(card))
            {
                this.selected.Remove(card);
            } else
            {
                this.selected.Add(card);
            }
        }

        public virtual void PlaySelected()
        {
            foreach (var cardData in this.selected)
            {
                CardView cardView = null;
                Dictionary<CardView, CardData> dict = null;

                foreach (var entry in this.tableCovered)
                {
                    if (entry.Value == cardData)
                    {
                        cardView = entry.Key;
                        dict = this.tableCovered;
                    }
                }
                foreach (var entry in this.tableOpen)
                {
                    if (entry.Value == cardData)
                    {
                        cardView = entry.Key;
                        dict = this.tableOpen;
                    }
                }
                foreach (var entry in this.hand)
                {
                    if (entry.Value == cardData)
                    {
                        cardView = entry.Key;
                        dict = this.hand;
                    }
                }
                dict?.Remove(cardView);
                cardView?.gameObject.SetActive(false);
            }
            this.selected.Clear();
            this.handSize = this.hand.Count;
            this.openCards = this.tableOpen.Count;
            this.coveredCards = this.tableCovered.Count;
        }

        public int CountAvailableMoves(FieldType field, CardData topOfPile)
        {
            var c = 0;
            foreach (var entry in this.DictFromField(field))
            {
                if (MoveChecker.IsMoveAdmissible(
                        topOfPile,
                        entry.Value
                    )) c++;
            }
            return c;
        }

        public void FlushAll()
        {
            foreach (var entry in this.hand) entry.Key.gameObject.SetActive(false);
            foreach (var entry in this.tableOpen) entry.Key.gameObject.SetActive(false);
            foreach (var entry in this.tableCovered) entry.Key.gameObject.SetActive(false);

            this.selected.Clear();
            this.handSize = this.selected.Count;
            this.tableOpen.Clear();
            this.openCards = this.tableOpen.Count;
            this.tableCovered.Clear();
            this.coveredCards = this.tableCovered.Count;
        }

        protected void InvokeGameStallingEvent()
        {
            this.OnGameStalling?.Invoke();
        }

        private void AddTo(GameObject container, FieldType field, CardData card)
        {
            var cardObject = Instantiate(cardPrefab, container.transform.position, container.transform.rotation, container.transform);
            var cardView = cardObject.GetComponent<CardView>();

            cardView.SetSprite(
                field switch
                {
                    FieldType.TableCovered => SpriteRetriever.CardBackSprite(),
                    FieldType.TableOpen => SpriteRetriever.CardSprite(card.CardSuit, card.CardRank),
                    _ => isPlayer ? SpriteRetriever.CardSprite(card.CardSuit, card.CardRank) : SpriteRetriever.CardBackSprite()
                }
            );
            cardView.SetVisible(true);
            cardView.SetClickable(this.isPlayer);

            cardView.OnCardClicked += this.HandleCardClick;

            this.DictFromField(field).Add(cardView, card);
        }

        private Dictionary<CardView, CardData> DictFromField(FieldType fieldType)
        {
            return fieldType switch
            {
                FieldType.TableCovered => tableCovered,
                FieldType.TableOpen => tableOpen,
                _ => hand,
            };
        }

        private void HandleCardClick(CardView cardView)
        {
            if (this.hand.TryGetValue(cardView, out var valueHand))
            {
                this.OnCardClicked?.Invoke(FieldType.Hand, valueHand);            
            } else if (this.tableOpen.TryGetValue(cardView, out var valueTableOpen))
            {
                this.OnCardClicked?.Invoke(FieldType.TableOpen, valueTableOpen);
            } else if (this.tableCovered.TryGetValue(cardView, out var valueTableCovered))
            {
                this.OnCardClicked?.Invoke(FieldType.TableCovered, valueTableCovered);
            }
        }
    }
}