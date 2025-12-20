using Player.Interfaces;
using UnityEngine;
using UnityEngine.UI;

namespace Player
{
    public class PlayerInteractor : MonoBehaviour
    {
        [Header("Interaction Settings")]
        [SerializeField] private float interactDistance = 3f;
        [SerializeField] private Camera playerCamera;
        [SerializeField] private KeyCode interactKey = KeyCode.E;

        [SerializeField] private Image interactionAim;

        private IInteractable _currentTarget;

        private bool _isActive = true;
        
        private void Update()
        {
            if(!_isActive)
                return;
            
            DetectInteractable();
            HandleInteraction();
        }

        public void SetActive(bool isActive) => _isActive = isActive;
        
        private void DetectInteractable()
        {
            _currentTarget = null;

            Ray ray = new (playerCamera.transform.position, playerCamera.transform.forward);
            if (!Physics.Raycast(ray, out RaycastHit hit, interactDistance))
            {
                interactionAim.enabled = false;
                return;   
            }
            
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();
            if (interactable != null)
            {
                _currentTarget = interactable;
                interactionAim.enabled = true;
            }
            else
            {
                interactionAim.enabled = false;
            }
        }

        private void HandleInteraction()
        {
            if (_currentTarget != null && Input.GetKeyDown(interactKey)) 
                _currentTarget.Interact();
        }
    }
}