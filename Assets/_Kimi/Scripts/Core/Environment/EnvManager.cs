using System;
using _Kimi.Scripts.Core.CardGame;
using _Kimi.Scripts.Core.Timer;
using UnityEngine;
using UnityEngine.UI;

namespace _Kimi.Scripts.Core.Environment
{
    public class EnvManager: MonoBehaviour
    {
        [SerializeField] private GameObject companion;
        [SerializeField] private CardGameController cardController;
        private Image _companionImage;
        private Button _companionButton;
        private bool _isPlaying = false;

        private void Awake()
        {
            this._companionImage = this.companion.GetComponent<Image>();
            this._companionImage.alphaHitTestMinimumThreshold = 0.4f;
            this._companionButton = this.companion.GetComponent<Button>();
        }

        private void Update()
        {
            if (!this.companion.activeInHierarchy && !LockHandler.IsGameLocked() &&  !this._isPlaying)
            {
                Debug.Log("Showing Companion");
                this.cardController.OnGameEnd += this.OnGameEnd;
                
                this.companion.SetActive(true);
                this._companionImage.sprite = Resources.Load<Sprite>("Sprites/Companion/CrossedArmsHappy");
                this._companionButton.onClick.AddListener(this.OnCompanionClicked);
            }
        }

        private void OnCompanionClicked()
        {
            this._isPlaying = true;
            LockHandler.SetLockTime();
            this.cardController.StartGame();
            this._companionImage.sprite = Resources.Load<Sprite>("Sprites/Companion/CardsNeutral");
            this._companionButton.onClick.RemoveAllListeners();
        }

        private void OnGameEnd(bool playerWon)
        {
            this._isPlaying = false;
            this.cardController.ClearTable();
            Debug.Log(playerWon ? "Player won the game" : "CPU won the game");

            //LockHandler.SetLockTime();
            this.companion.SetActive(false);
        }
    }
}