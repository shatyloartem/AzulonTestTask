using System;
using Core.GameStateController.Utilities;
using UnityEngine;

namespace Core.GameStateController
{
    public class GameStateController : MonoBehaviour
    {
        public GameState CurrentState { get; private set; } = GameState.Gameplay;
        
        public event Action<GameState> OnStateChanged;

        private void Start() => OnStateChanged?.Invoke(CurrentState);

        public void SetState(GameState newState)
        {
            if(CurrentState == newState)
                return;
            
            CurrentState = newState;
            OnStateChanged?.Invoke(CurrentState);
        }
    }
}