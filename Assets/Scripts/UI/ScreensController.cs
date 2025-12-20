using System;
using Core;
using Core.Utilities;
using UnityEngine;

namespace UI
{
    public class ScreensController : MonoBehaviour
    {
        [SerializeField] private GameObject inventoryScreen;
        
        private GameStateController _stateController;
        
        public void Construct(GameStateController stateController)
        {
            _stateController = stateController;
            _stateController.OnStateChanged += OnGameStateChangedHandler;
            OnGameStateChangedHandler(_stateController.CurrentState);
        }

        private void OnDestroy()
        {
            _stateController.OnStateChanged -= OnGameStateChangedHandler;
        }

        private void OnGameStateChangedHandler(GameState state)
        {
            inventoryScreen.SetActive(state == GameState.Inventory);
        }
    }
}