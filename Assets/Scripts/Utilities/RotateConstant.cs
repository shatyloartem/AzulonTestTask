using UnityEngine;

namespace Utilities
{
    public class RotateConstant : MonoBehaviour
    {
        [SerializeField] private float rotationSpeed;
        [SerializeField] private Vector3 direction = Vector3.forward;
        
        private void Update() => transform.Rotate(direction, rotationSpeed * Time.deltaTime);
    }
}
