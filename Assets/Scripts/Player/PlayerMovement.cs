using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float sprintMultiplier = 1.5f;
        [SerializeField] private float gravity = -9.81f;
        [SerializeField] private float jumpHeight = 1.5f;
        
        private CharacterController _controller;
        private Vector3 _velocity;
        private bool _isGrounded;
        private bool _isActive = true;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            if (!_isActive)
                return;
            
            Move();
            ApplyGravity();
        }

        public void SetActive(bool isActive) => _isActive = isActive;
        
        private void Move()
        {
            _isGrounded = _controller.isGrounded;

            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");

            Vector3 move = transform.right * horizontal + transform.forward * vertical;
            float speed = moveSpeed;

            if (Input.GetKey(KeyCode.LeftShift))
                speed *= sprintMultiplier;

            _controller.Move(move * (speed * Time.deltaTime));

            if (Input.GetButtonDown("Jump") && _isGrounded)
                _velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        private void ApplyGravity()
        {
            if (_isGrounded && _velocity.y < 0)
                _velocity.y = -2f;

            _velocity.y += gravity * Time.deltaTime;
            _controller.Move(_velocity * Time.deltaTime);
        }
    }
}
