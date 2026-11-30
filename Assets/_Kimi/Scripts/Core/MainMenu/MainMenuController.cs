using System;
using _Kimi.Scripts.Core.Timer;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// TODO - implement start of card game

namespace _Kimi.Scripts.Core.MainMenu
{
    public class MainMenuController: MonoBehaviour
    {
        [SerializeField] private Text welcomeMessageText;
        [SerializeField] private Button meetCompanionButton;
        [SerializeField] private Button playCardsButton;
        [SerializeField] private Button relaxationExercisesButton;
        [SerializeField] private Button quitGameButton;

        private void Update()
        {
            if (LockHandler.CheckGameLocked())
            {
                meetCompanionButton.enabled = false;
                this.welcomeMessageText.text = "Your companion is not home now.\n" + "He'll be back in " +
                                               LockHandler.GetTimeLeft().ToString(@"hh\:mm\:ss");
            }
            else
            {
                meetCompanionButton.enabled = true;
                this.welcomeMessageText.text = "Welcome back!\n" + "Come in when you're ready.";
            }
        }

        public void OnMeetCompanionClicked()
        {
            LockHandler.SetLockTime();
            SceneManager.LoadScene("MAINscene");
        }

        public void OnPlayCardsClicked()
        {
            this.welcomeMessageText.text = "Feature to be implemented, stay tuned!";
        }

        public void OnRelaxationExercisesClicked()
        {
            this.welcomeMessageText.text = "Feature to be implemented, stay tuned!";
        }

        public void OnQuitGameClicked()
        {
            Application.Quit();
        }
    }
}