using System;
using _Kimi.Scripts.Core.CardGame;
using _Kimi.Scripts.Core.Dialogue;
using _Kimi.Scripts.Core.Saves;
using _Kimi.Scripts.Core.Timer;
using Fungus;
using UnityEngine;
using UnityEngine.UI;

// TODO - implement solitaire logic

namespace _Kimi.Scripts.Core
{
    public class MainController: MonoBehaviour
    {
        private GameState _gameState = GameState.Waiting;
        private Button _companionButton;
        private ChapterDialogueManager _dialogueManager = new();
        private int _chapterNumber;
        private bool _isDeckStillFull;
        private bool _companionSaidBothLines;
        private bool _forceLocked;
        [SerializeField] private Flowchart dialogue;
        [SerializeField] private CardGameController cardGameController;
        [SerializeField] private GameObject companionContainer;
        [SerializeField] private GameObject coffeePots;
        [SerializeField] private GameObject placeholderDeck;

        public void StartCardGame()
        {
            this.StateTransition(GameState.Durak);
        }

        public void OnCardGameRefused()
        {
            this.StateTransition(GameState.CompanionWaiting);
        }

        public void OnPlaceholderDeckClicked()
        {
            if (this._gameState == GameState.CompanionWaiting)
                this.dialogue.SendFungusMessage("StartCardsAfterRefusal");
            else if (this._gameState == GameState.Waiting)
            {
                this.StateTransition(GameState.Solitaire);
            }
        }

        public void ShowCoffeePots()
        {
            this.coffeePots.SetActive(true);
        }

        public void HideCoffeePots()
        {
            this.coffeePots.SetActive(false);
        }

        public void OnCompanionLeft()
        {
            ChapterSaveHandler.SaveChapterComplete();
            LockHandler.SetLockTime();
            this.StateTransition(GameState.Waiting);
        }

        public void ShowPlaceholderDeck()
        {
            this.placeholderDeck.SetActive(true);
        }

        private void Awake()
        {
            this._companionButton = this.companionContainer.GetComponent<Button>();
            this.cardGameController.OnPlayerMove += this.OnPlayerDurakMove;
            this.cardGameController.OnGameEnd += this.OnDurakGameOver;
        }

        private void Update()
        {
            if (!this._forceLocked && this._gameState == GameState.Waiting && !LockHandler.IsGameLocked())
            {
                this._chapterNumber = ChapterSaveHandler.GetCurrentChapter();
                var returnCode = this._dialogueManager.LoadChapter(this._chapterNumber);

                if (returnCode == 0) this.StateTransition(GameState.Welcome);
                else
                {
                    this._forceLocked = true;
                    this.dialogue.SendFungusMessage("MissingChapterDisclaimer");
                }
            }
        }

        private void OnDurakGameOver(bool playerWon)
        {
            if (this._dialogueManager.IsChapterOver()) this.StateTransition(GameState.Farewell);
            else this.dialogue.SendFungusMessage("NewCardGame" + (playerWon ? "Negative" : "Positive"));
        }

        private void OnCompanionClicked()
        {
            var line = this._dialogueManager.GetNextLine();
            if (line == "") this.StateTransition(GameState.Farewell);
            else
            {
                this.dialogue.SetStringVariable("NextLine", line);
                this.dialogue.SendFungusMessage("SayNextLineCrossedArmsApprehensive");
            }
        }

        private void OnPlayerDurakMove(int deckSize, bool wasPileFlushed, bool wasMoveInadmissible, bool didCpuDraw)
        {
            if (wasPileFlushed)
            {
                this.dialogue.SendFungusMessage("OnPlayerFlushPile");
            } else if (wasMoveInadmissible)
            {
                this.dialogue.SendFungusMessage("OnPlayerInadmissibleMove");
            } else if (didCpuDraw)
            {
                this.dialogue.SendFungusMessage("OnCpuDraw");
            } else if (this._isDeckStillFull && deckSize <= 26)
            {
                this._isDeckStillFull = false;
                var line = this._dialogueManager.GetNextLine();

                if (line != "")
                {
                    this.dialogue.SetStringVariable("NextLine", line);
                    this.dialogue.SendFungusMessage("SayNextLineCardsApprehensive");
                }
            } else if (!this._isDeckStillFull && !this._companionSaidBothLines && deckSize == 0)
            {
                this._companionSaidBothLines = true;
                var line = this._dialogueManager.GetNextLine();

                if (line != "")
                {
                    this.dialogue.SetStringVariable("NextLine", line);
                    this.dialogue.SendFungusMessage("SayNextLineCardsApprehensive");
                }
            } else this.dialogue.SendFungusMessage("CardMoveInterlude");
        }

        private void StartCpuMove()
        {
            this.cardGameController.PerformCpuMove();
        }

        private void StateTransition(GameState state)
        {
            while (true)
            {
                if (this._gameState == GameState.CompanionWaiting || this._gameState == GameState.Waiting)
                    this.placeholderDeck.SetActive(false);
                if (this._gameState == GameState.CompanionWaiting)
                    this._companionButton.onClick.RemoveAllListeners();
                this._gameState = state;
                switch (state)
                {
                    case GameState.Welcome:
                        this.dialogue.SendFungusMessage("WelcomeChapter" + this._chapterNumber);
                        break;
                    case GameState.Waiting:
                        this.dialogue.SendFungusMessage("WaitingForCompanion");
                        break;
                    case GameState.CompanionWaiting:
                        this.ShowPlaceholderDeck();
                        this._companionButton.onClick.AddListener(this.OnCompanionClicked);
                        break;
                    case GameState.Durak:
                        this.cardGameController.StartGame();
                        this._isDeckStillFull = true;
                        this._companionSaidBothLines = false;
                        break;
                    case GameState.Solitaire:
                        this.dialogue.SendFungusMessage("MissingSolitaireDisclaimer");
                        this.ShowPlaceholderDeck(); // TODO - remove on solitaire implemented
                        this._gameState = GameState.Waiting; // TODO - remove on solitaire implemented
                        break;
                    case GameState.Farewell:
                        this.dialogue.SendFungusMessage("FarewellChapter" + this._chapterNumber);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(state), state, null);
                }

                break;
            }
        }
    }
}