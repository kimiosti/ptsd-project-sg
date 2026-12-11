using System;
using _Kimi.Scripts.Core.CardGame;
using _Kimi.Scripts.Core.Dialogue;
using _Kimi.Scripts.Core.Saves;
using _Kimi.Scripts.Core.Timer;
using Fungus;
using UnityEngine;
using UnityEngine.UI;

namespace _Kimi.Scripts.Core
{
    public class MainController: MonoBehaviour
    {
        private GameState _gameState = GameState.Waiting;
        private GameState _previousState;
        private Button _companionButton;
        private ChapterDialogueManager _dialogueManager = new();
        private int _chapterNumber;
        [SerializeField] private Flowchart dialogue;
        [SerializeField] private CardGameController cardGameController;
        [SerializeField] private GameObject companionContainer;

        public void StartCardGame()
        {
            this.StateTransition(GameState.Durak);
        }

        public void OnCardGameRefused()
        {
            this.StateTransition(GameState.CompanionWaiting);
        }

        private void Awake()
        {
            this._chapterNumber = ChapterSaveHandler.GetCurrentChapter();
            this._dialogueManager.LoadChapter(this._chapterNumber);
            this._companionButton = this.companionContainer.GetComponent<Button>();
            this.cardGameController.OnGameEnd += this.OnDurakGameOver;
        }

        private void Update()
        {
            if (this._gameState == GameState.Waiting && !LockHandler.IsGameLocked())
            {
                this.StateTransition(GameState.Welcome);
            }
        }

        private void OnDurakGameOver(bool playerWon)
        {
            if (this._dialogueManager.IsChapterOver()) this.StateTransition(GameState.Farewell);
            else this.dialogue.SendFungusMessage("NewCardGame" + (playerWon ? "Negative" : "Positive"));
        }

        private void StateTransition(GameState state)
        {
            while (true)
            {
                if (state != this._gameState)
                {
                    this._previousState = this._gameState;
                    this._gameState = state;
                }
                switch (state)
                {
                    case GameState.Welcome:
                        dialogue.SendFungusMessage("Welcome" + this._chapterNumber);
                        break;
                    case GameState.Waiting:
                        // TODO - show the deck for the solitaire, and set up the listener
                        break;
                    case GameState.CompanionWaiting:
                        // TODO - show the deck to start Durak game, and set up companion listener to start chatting without game
                        break;
                    case GameState.Durak:
                        this.cardGameController.StartGame();
                        break;
                    case GameState.Solitaire:
                        // TODO - launch solitaire game
                        break;
                    case GameState.Farewell:
                        // TODO - save, launch farewell dialogue, and reset to waiting state
                        //ChapterSaveHandler.SaveChapterComplete();
                        //this.dialogue.SendFungusMessage("Farewell" + this._chapterNumber);
                        //LockHandler.SetLockTime();
                        //state = GameState.Waiting;
                        //continue;
                        break; // TODO - remove
                    default:
                        throw new ArgumentOutOfRangeException(nameof(state), state, null);
                }

                break;
            }
        }
    }
}