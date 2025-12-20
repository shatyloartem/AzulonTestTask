using System;
using Core;
using Core.GameStateController;
using Core.GameStateController.Utilities;
using UnityEngine;

namespace Player
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private PlayerInteractor playerInteractor;
        [SerializeField] private CameraController cameraController;

        private GameStateController _stateController;
        
        public void Construct(GameStateController stateController)
        {
            _stateController = stateController;
            
            stateController.OnStateChanged += GameStateChangedHandler;
        }

        private void OnDestroy()
        {
            _stateController.OnStateChanged -= GameStateChangedHandler;
        }

        private void GameStateChangedHandler(GameState state)
        {
            SetPlayerActive(state == GameState.Gameplay);
        }
        
        private void SetPlayerActive(bool isActive)
        {
            playerMovement.SetActive(isActive);
            playerInteractor.SetActive(isActive);
            cameraController.SetActive(isActive);

            if (!isActive) 
                return;
            
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}