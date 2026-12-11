using System;
using _Kimi.Scripts.Core.CardGame;
using _Kimi.Scripts.Core.Timer;
using Fungus;
using UnityEngine;
using UnityEngine.UI;

namespace _Kimi.Scripts.Core.Environment
{
    public class EnvManager: MonoBehaviour
    {
        [SerializeField] private GameObject companion;
        [SerializeField] private CardGameController cardController;
        [SerializeField] private Flowchart cardGameDialogueFlowchart;
        private Button _companionButton;
        private bool _isCompanionThere = false;

        private void Awake()
        {
            this._companionButton = this.companion.GetComponent<Button>();
        }

        private void Update()
        {
            if (!_isCompanionThere && !LockHandler.IsGameLocked())
            {
                this._isCompanionThere = true;
                this.cardGameDialogueFlowchart.SendFungusMessage("StartWelcome");
            }
        }

        public void SetUpCompanionButton()
        {
            this.cardController.OnGameEnd += this.OnGameEnd;
            this._companionButton.onClick.AddListener(this.OnCompanionClicked);
        }

        private void OnCompanionClicked()
        {
            LockHandler.SetLockTime();
            this.cardGameDialogueFlowchart.SendFungusMessage("StartCards");
            this._companionButton.onClick.RemoveAllListeners();
        }

        private void OnGameEnd(bool playerWon)
        {
            this.cardController.ClearTable();
            // Add end of game dialogue, and clear companion sprite
        }
    }
}