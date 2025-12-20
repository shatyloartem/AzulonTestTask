using Core;
using Core.GameStateController;
using Core.GameStateController.Utilities;
using UnityEngine;

namespace UI
{
    public class ScreensController : MonoBehaviour
    {
        [SerializeField] private GameObject inventoryScreen;
        [SerializeField] private GameObject shopScreen;
        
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
            if (state is GameState.Inventory or GameState.Shop)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            
            inventoryScreen.SetActive(state == GameState.Inventory);
            shopScreen.SetActive(state == GameState.Shop);
        }
    }
}