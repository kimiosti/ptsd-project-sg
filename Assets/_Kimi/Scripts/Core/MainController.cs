using System;
using _Kimi.Scripts.Core.CardGame;
using _Kimi.Scripts.Core.Dialogue;
using _Kimi.Scripts.Core.Saves;
using _Kimi.Scripts.Core.Solitaire;
using _Kimi.Scripts.Core.Timer;
using Fungus;
using UnityEngine;
using UnityEngine.UI;

namespace _Kimi.Scripts.Core
{
    public class MainController: MonoBehaviour
    {
        private GameState _gameState;
        private Button _companionButton;
        private ChapterDialogueManager _dialogueManager;
        private int _chapterNumber;
        private bool _isDeckStillFull;
        private bool _companionSaidBothLines;
        private bool _isChapterOver;
        private bool _forceLocked;
        [SerializeField] private Flowchart dialogue;
        [SerializeField] private CardGameController cardGameController;
        [SerializeField] private SolitaireController solitaireController;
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

        public void StartCpuMove()
        {
            this.cardGameController.PerformCpuMove();
        }

        public void StartSolitaireGame()
        {
            this.solitaireController.InitGameParams();
            this.LayCardsForSolitaireRound();
        }

        public void LayCardsForSolitaireRound()
        {
            this.solitaireController.ClearTable();
            this.solitaireController.LayCardsForNewRound();            
        }

        public void StartSolitaireRound()
        {
            this.solitaireController.CoverCardsForRoundStart();
        }

        public void ClearSolitaireCardsPair()
        {
            this.solitaireController.ClearFlipped();
        }

        public void ExitFromSolitaire()
        {
            this.solitaireController.ClearTable();
            this.ShowPlaceholderDeck();
            this._gameState = GameState.Waiting;
        }

        public void HandleCardGameStalling()
        {
            this.dialogue.SendFungusMessage("CardGameTie");
        }

        public void EndCardGameWithATie()
        {
            if (this._isChapterOver) this.StateTransition(GameState.Farewell);
            else this.StateTransition(GameState.Durak);
        }

        private void Awake()
        {
            this._companionButton = this.companionContainer.GetComponent<Button>();
            this.cardGameController.OnPlayerMove += this.OnPlayerDurakMove;
            this.cardGameController.OnGameEnd += this.OnDurakGameOver;
            this.solitaireController.OnCardsLaidForNewRound += this.OnSolitaireCardsLaidForNewround;
            this.solitaireController.OnBadSolitaireMove += this.OnBadSolitaireMove;
            this.solitaireController.OnGoodSolitaireMove += this.OnGoodSolitaireMove;
            this.solitaireController.OnSolitaireTableClear += this.OnSolitaireTableClear;
            this.cardGameController.OnGameStalling += this.HandleCardGameStalling;
            this._dialogueManager = new();

            if (LockHandler.IsGameLocked()) this.StateTransition(GameState.Waiting);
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
                } else this._isChapterOver = true;
            } else if (!this._isDeckStillFull && !this._companionSaidBothLines && deckSize == 0)
            {
                this._companionSaidBothLines = true;
                var line = this._dialogueManager.GetNextLine();

                if (line != "")
                {
                    this.dialogue.SetStringVariable("NextLine", line);
                    this.dialogue.SendFungusMessage("SayNextLineCardsApprehensive");
                } else this._isChapterOver = true;
            } else this.dialogue.SendFungusMessage("CardMoveInterlude");
        }

        private void OnSolitaireCardsLaidForNewround(double memorySeconds)
        {
            this.dialogue.SetFloatVariable("SolitaireWaitTime", (float)memorySeconds);
            this.dialogue.SendFungusMessage("SolitaireCardsLaidForNewRound");
        }

        private void OnBadSolitaireMove()
        {
            this.dialogue.SendFungusMessage("SolitaireBadMove");
        }

        private void OnGoodSolitaireMove()
        {
            this.dialogue.SendFungusMessage("SolitaireGoodMove");
        }

        private void OnSolitaireTableClear()
        {
            this.solitaireController.ClearTable();
            this.solitaireController.UpdateGameParams();
            this.dialogue.SendFungusMessage("SolitaireTableClear");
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
                        this._isChapterOver = false;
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
                        this.dialogue.SendFungusMessage("StartSolitaire");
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