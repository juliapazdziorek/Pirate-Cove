using System.Collections;
using SaveSystem;
using UnityEngine;
using EventSystems;
using Unity.VisualScripting;
namespace PlayerConfigNamespace
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class BasicPlayerMovement : MonoBehaviour
    {
        private Rigidbody2D _rb;
        private float _xInput;
        public float CurrentSpeed;
        public bool IsKnockedback = false;
        public bool cutScene;
        public LayerMask GroundLayer;
        private bool _coyoteeCheck;
        [SerializeField] public PlayerConfig settings;
        [SerializeField] private float speed;
        [SerializeField] private bool performJump;
        [SerializeField] public float jumpForce;
        public bool isGrounded;
        [SerializeField] private float maxSpeed;
        [SerializeField] private float decceleration;
        [SerializeField] private float cooldown;
        [SerializeField] private bool doubleJump;
        [SerializeField] private bool canDoubleJump;
        [SerializeField] private bool performDoubleJump;
        [SerializeField] private bool coyoteeTime;
        [SerializeField] private Vector2 boxSize;
        [SerializeField] private float castDistance;
        public bool InAir;
        public Animator animator;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }
        private void OnEnable()
        {
            GameEventSystem.OnCutScene += StopMovement;
            GameEventSystem.OnFinishCutScene += StartMovement;
        }
        private void OnDisable()
        {
            GameEventSystem.OnCutScene -= StopMovement;
            GameEventSystem.OnFinishCutScene -= StartMovement;
        }
        // Start is called before the first frame update
        void Start()
        {
            speed = settings.speed;
            maxSpeed = settings.maxSpeed;
            decceleration = settings.decceleration;
            jumpForce = settings.jumpForce;
            cooldown = settings.jumpCooldown;
            canDoubleJump = settings.allowDoubleJump;
            boxSize = settings.boxSize;
            castDistance = settings.castDistance;
            cutScene = false;
            GroundLayer = LayerMask.GetMask("Ground");
            PlayerPrefs.SetString("LastLevel", "KubaScene");
            PlayerPrefs.Save();
        }

        // Update is called once per frame
        void Update()
        {
            _xInput = Input.GetAxis("Horizontal");
            // Check for ground
            checkGrounded();
            // jump handling
            if (Input.GetButton("Jump") && (isGrounded || coyoteeTime))
            {
                performJump = true;
                coyoteeTime = false;
            }
            else if (Input.GetButtonDown("Jump") && canDoubleJump)
            {
                performDoubleJump = true;
            }
        }

        private void FixedUpdate()
        {
            if (!cutScene)
            {
                if (IsKnockedback)
                {
                    return;
                }
                // Limit max speed
                if (CurrentSpeed > maxSpeed)
                {
                    CurrentSpeed = maxSpeed;
                }
                if (CurrentSpeed < -maxSpeed)
                {
                    CurrentSpeed = -maxSpeed;
                }
                // Handle decceleration
                if (!Input.GetButton("Horizontal"))
                {
                    Deccelerate();
                }
                // Handle horizontal movement
                _rb.velocity = new Vector2(CurrentSpeed + (_xInput * speed), _rb.velocity.y);
                // Handle jumping
                if (performJump)
                {
                    Jump();

                }
                if (performDoubleJump)
                {
                    DoubleJump();
                }
                CurrentSpeed = _rb.velocity.x;
            }
        }

        public void StopMovement()
        {
            if (_rb == null) return;
            cutScene = true;
            GetComponent<PlayerHealth>().canBeDamaged = false;
            speed = 0;
            _rb.velocity = new Vector2(0, 0);
            if (GameController.Instance.hasSword)
            {
                animator = GetComponent<Animator>();
                animator.Play("Player idle sword");
                animator.speed = 0;
            }
            else
            {
                animator = GetComponent<Animator>();
                animator.Play("Player Idle");
                animator.speed = 0;
            }
        }
        public void StartMovement()
        {
            if (_rb == null) return;
            cutScene = false;
            GetComponent<PlayerHealth>().canBeDamaged = true;
            speed = settings.speed;
            _rb.velocity = new Vector2(CurrentSpeed + (_xInput * speed), _rb.velocity.y);
            if (GameController.Instance.hasSword)
            {
                animator = GetComponent<Animator>();
                animator.speed = 1;
            }
            else
            {
                animator = GetComponent<Animator>();
                animator.speed = 1;
            }
        }

        public void checkGrounded()
        {
            /*
                Boxcast system for checking if there is ground
                JumpCooldown to allow smoother jumping and holding space to jump with buffering
                coyoteetime to allow player to jump for a short period of time after losing ground
            */
            if (Physics2D.BoxCast(transform.position, boxSize, 0, -transform.up, castDistance, GroundLayer))
            {
                InAir = false;
                StartCoroutine(JumpCooldown());
                _coyoteeCheck = true;
            }
            else
            {
                InAir = true;
                if (_coyoteeCheck)
                {
                    StartCoroutine(CoyoteeTime());
                    _coyoteeCheck = false;
                }
                isGrounded = false;
            }
        }

        private IEnumerator JumpCooldown()
        {
            yield return new WaitForSeconds(cooldown);
            isGrounded = true;
            canDoubleJump = true;
        }

        private IEnumerator CoyoteeTime()
        {
            yield return new WaitForSeconds(0.08f);
            coyoteeTime = false;
        }

        private void OnDrawGizmos()
        {
            Gizmos.DrawWireCube(transform.position - transform.up * castDistance, boxSize);
        }

        private void Jump()
        {
            _rb.velocity = new Vector2(_rb.velocity.x, jumpForce * 2);
            performJump = false;
        }

        private void DoubleJump()
        {
            _rb.velocity = new Vector2(_rb.velocity.x, jumpForce * 2);
            performDoubleJump = false;
            canDoubleJump = false;
        }

        private void Deccelerate()
        {
            if (CurrentSpeed > 0)
            {
                CurrentSpeed -= decceleration;
            }
            else if (CurrentSpeed < 0)
            {
                CurrentSpeed += decceleration;
            }

            if (Mathf.Abs(CurrentSpeed) < decceleration)
            {
                CurrentSpeed = 0f;
            }
        }


    }

}
