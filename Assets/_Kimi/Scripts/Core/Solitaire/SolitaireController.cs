using System;
using System.Collections.Generic;
using _Kimi.Scripts.Core.CardGame;
using _Kimi.Scripts.Core.CardGame.Audio;
using _Kimi.Scripts.Core.Utils;
using _Kimi.Scripts.Gameplay.CardGame;
using _Kimi.Scripts.UI.CardGame;
using UnityEngine;

namespace _Kimi.Scripts.Core.Solitaire
{
    public class SolitaireController: MonoBehaviour
    {
        private const int MAX_CARD_NUM = 12;
        private const double TIME_DECREASE_FACTOR = 0.9;
        private readonly List<CardData> _cards = new();
        private int _numOfCards;
        private double _memorySeconds;
        private CardView _flipped;
        private CardView _secondFlipped;
        private AudioSource _cardAudioSource;
        private readonly Dictionary<CardView, CardData> _cardsOnTable = new();
        [SerializeField] private GameObject cardsContainer;
        [SerializeField] private GameObject cardPrefab;
        public event Action<double> OnCardsLaidForNewRound;
        public event Action OnBadSolitaireMove;
        public event Action OnGoodSolitaireMove;
        public event Action OnSolitaireTableClear;

        private void Awake()
        {
            _cards.Add(new CardData(Suit.Spades, Rank.Ace));
            _cards.Add(new CardData(Suit.Hearts, Rank.Ace));
            _cards.Add(new CardData(Suit.Spades, Rank.Five));
            _cards.Add(new CardData(Suit.Hearts, Rank.Five));
            _cards.Add(new CardData(Suit.Spades, Rank.King));
            _cards.Add(new CardData(Suit.Hearts, Rank.King));
            _cards.Add(new CardData(Suit.Spades, Rank.Ten));
            _cards.Add(new CardData(Suit.Hearts, Rank.Ten));
            _cards.Add(new CardData(Suit.Spades, Rank.Three));
            _cards.Add(new CardData(Suit.Hearts, Rank.Three));
            _cards.Add(new CardData(Suit.Spades, Rank.Queen));
            _cards.Add(new CardData(Suit.Hearts, Rank.Queen));

            this._cardAudioSource = this.cardsContainer.GetComponent<AudioSource>();
        }

        public void InitGameParams()
        {
            this._numOfCards = 6;
            this._memorySeconds = 5.0;
        }

        public void UpdateGameParams()
        {
            if (this._numOfCards == MAX_CARD_NUM) this._memorySeconds *= TIME_DECREASE_FACTOR;
            if (this._numOfCards < MAX_CARD_NUM) this._numOfCards += 2;
        }

        public void LayCardsForNewRound()
        {
            List<CardData> cardsAtPlay = new();

            for (int i=0; i<this._numOfCards; i++)
            {
                cardsAtPlay.Add(this._cards[i]);
            }

            cardsAtPlay.Shuffle();

            foreach (var card in cardsAtPlay)
            {
                var cardObject = Instantiate(
                    this.cardPrefab,
                    this.cardsContainer.transform.position,
                    this.cardsContainer.transform.rotation,
                    this.cardsContainer.transform
                );

                var cardView = cardObject.GetComponent<CardView>();

                cardView.SetSprite(SpriteRetriever.CardSprite(card.CardSuit, card.CardRank));
                cardView.SetVisible(true);

                this._cardsOnTable.Add(cardView, card);
            }

            this.OnCardsLaidForNewRound?.Invoke(this._memorySeconds);
        }

        public void CoverCardsForRoundStart()
        {
            foreach (var entry in this._cardsOnTable)
            {
                entry.Key.SetSprite(SpriteRetriever.CardBackSprite());
                entry.Key.OnCardClicked+=this.OnCardClicked;
                entry.Key.SetClickable(true);
            }
        }

        public void ClearTable()
        {
            foreach (var entry in this._cardsOnTable)
            {
                entry.Key.gameObject.SetActive(false);
            }

            this._cardsOnTable.Clear();
            this._flipped = null;
            this._secondFlipped = null;
        }

        public void ClearFlipped()
        {
            this._flipped.SetVisible(false);
            this._flipped.SetClickable(false);
            this._secondFlipped.SetVisible(false);
            this._secondFlipped.SetClickable(false);

            this._flipped = null;
            this._secondFlipped = null;

            var areThereCardsLeft = false;

            foreach (var entry in this._cardsOnTable)
            {
                if (entry.Key.IsVisible()) areThereCardsLeft = true;
            }

            if (!areThereCardsLeft) this.OnSolitaireTableClear?.Invoke();
        }

        private void OnCardClicked(CardView card)
        {
            if (this._flipped == null)
            {
                this._flipped = card;
                var cardData = this._cardsOnTable[card];
                card.SetSprite(SpriteRetriever.CardSprite(cardData.CardSuit, cardData.CardRank));
            } else if (this._flipped == card)
            {
                this._flipped = null;
                card.SetSprite(SpriteRetriever.CardBackSprite());
            } else if (this._cardsOnTable[_flipped].CardRank != this._cardsOnTable[card].CardRank)
            {
                this._secondFlipped = card;
                var cardData = this._cardsOnTable[card];
                card.SetSprite(SpriteRetriever.CardSprite(cardData.CardSuit, cardData.CardRank));
                this.OnBadSolitaireMove?.Invoke();
            } else if (this._cardsOnTable[_flipped].CardRank == this._cardsOnTable[card].CardRank)
            {
                this._secondFlipped = card;
                var cardData = this._cardsOnTable[card];
                card.SetSprite(SpriteRetriever.CardSprite(cardData.CardSuit, cardData.CardRank));
                this.OnGoodSolitaireMove?.Invoke();
            }

            CardSoundPlayer.PlayRandomCardPlayedSound(this._cardAudioSource);
        }
    }
}