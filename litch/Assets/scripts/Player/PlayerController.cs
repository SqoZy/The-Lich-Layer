    using System.Collections;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed;
    [SerializeField] private float sprintSpeed;
    private bool sprintIsOn;
    private float moveSpeed;
    private Vector2 moveInput;
    private const float movementForceMultiplier = 10f;

    [Header("Ground Check")]
    [SerializeField] private float playerHeight;
    [SerializeField] private float groundDrag;
    [SerializeField] private LayerMask groundLayer;
    private bool isGrounded;
    private const float groundCheckDistanceMultiplier = 0.5f;
    private const float groundCheckOffset = 0.2f;

    [Header("Jumping")]
    [SerializeField] private float jumpForce;
    [SerializeField] private float jumpCooldown;
    [SerializeField] private float airMultiplier;
    private bool canJump;

    [Header("Health")]
    private readonly float maxHealth = 100;
    private float curHealth;
    private HealthManager healthManager;

    [Header("Dash")]
    [SerializeField] private float dashCooldown = 1f;
    [SerializeField] private float dashForce = 10f;
    [SerializeField] private float dashDuration = 0.2f;
    private bool canDash;
    private bool isDashing;

    [Header("Misc")]
    [SerializeField] private Rigidbody playerRigidbody;
    [SerializeField] private Transform orientation;
    private Vector3 moveDirection;
    public static Action shootInput;
    public static Action reloadInput;
    public static Action aimInput;
    public static Action<InputValue> switchWeaponInput;
    public static Action<float> SendSpeed;
    public static Action<bool> OnPlayerJumpOrLand;
    private PlayerControls playerControls;
    private BossController boss;
    private Vector3 movementForce;
    private PlayerSound playerSound;

    private void Awake()
    {
        playerControls = new PlayerControls();
    }

    private void Start()
    {
        playerRigidbody = GetComponent<Rigidbody>();
        playerRigidbody.freezeRotation = true;

        canJump = true;
        jumpCooldown = 0f;
        moveSpeed = walkSpeed;

        canDash = true;
        isDashing = false;

        curHealth = maxHealth;

        healthManager = FindObjectOfType<HealthManager>();
        boss = GameObject.Find("Boss").GetComponent<BossController>();
        playerSound = GetComponentInChildren<PlayerSound>();
    }

    private void Update()
    {
        SpeedControl();
        AnimationControl();
    }

    private void FixedUpdate()
    {
        bool wasGrounded = isGrounded;
        isGrounded = IsGrounded();
        MovePlayer();

        if (!wasGrounded && isGrounded) OnPlayerJumpOrLand?.Invoke(false); // Trigger the land event with false
    }

    public void TakeDamage(float damage)
    {
        if (curHealth > 0)
        {
            curHealth -= damage;
            healthManager.TakeDamage(true, damage);
        }
        else
        {
            if (SceneManager.GetActiveScene().name == "CastleScene") 
            {
                SceneManager.LoadScene("GameEndCastle", LoadSceneMode.Single);
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
            else if (SceneManager.GetActiveScene().name == "CaveScene")
            {
                SceneManager.LoadScene("GameEndCave", LoadSceneMode.Single);
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }        
        }
    }

    private bool IsGrounded() => Physics.Raycast(transform.position, Vector3.down, playerHeight * groundCheckDistanceMultiplier + groundCheckOffset, groundLayer);

    private void MovePlayer()
    {
        if (isDashing) return;
        moveDirection = orientation.forward * moveInput.y + orientation.right * moveInput.x;
        movementForce = moveDirection.normalized * moveSpeed * movementForceMultiplier;

        if (isGrounded)
        {
            playerRigidbody.AddForce(movementForce);
            if (moveInput != Vector2.zero) playerSound.PlayRunningSound();
            else playerSound.StopRunningSound();
        }
        else
        {
            playerRigidbody.AddForce(movementForce * airMultiplier);
            playerSound.StopRunningSound();
        }
    }

    private void SpeedControl()
    {
        if (isDashing) return;
        Vector3 flatvel = new(playerRigidbody.velocity.x, 0, playerRigidbody.velocity.z);

        if (flatvel.magnitude > moveSpeed)
        {
            Vector3 limitedVel = flatvel.normalized * moveSpeed;
            playerRigidbody.velocity = new Vector3(limitedVel.x, playerRigidbody.velocity.y, limitedVel.z);
        }
        if (isGrounded) playerRigidbody.drag = groundDrag;
        else playerRigidbody.drag = 0;
    }

    private void OnJump()
    {
        if (canJump && isGrounded)
        {
            playerRigidbody.velocity = new Vector3(playerRigidbody.velocity.x, 0f, playerRigidbody.velocity.z);
            playerRigidbody.AddForce(Vector2.up * jumpForce, ForceMode.Impulse);
            canJump = false;
            OnPlayerJumpOrLand?.Invoke(true); // Trigger the jump event with true
            Invoke(nameof(ResetJump), jumpCooldown);
        }
    }

    private void ResetJump() => canJump = true;
    private void OnMove(InputValue inputvalue) => moveInput = inputvalue.Get<Vector2>();
    private void OnShoot() => shootInput?.Invoke();
    private void OnReload() => reloadInput?.Invoke();
    private void OnSwitchWeapon(InputValue value) => switchWeaponInput?.Invoke(value);
    private void OnAim() => aimInput?.Invoke();
    private void OnDash() => _ = canDash ? StartCoroutine(Dash()) : null;

    private IEnumerator Dash()
    {
        playerSound.StopRunningSound();
        canDash = false;
        isDashing = true;
        playerRigidbody.useGravity = false;

        if (moveDirection == Vector3.zero) moveDirection = orientation.forward;
        playerRigidbody.velocity = new Vector3(moveDirection.normalized.x * dashForce, 0, moveDirection.normalized.z * dashForce);

        yield return new WaitForSeconds(dashDuration);
        playerRigidbody.useGravity = true;
        isDashing = false;

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    private void AnimationControl()
    {
        float speed = new Vector3(playerRigidbody.velocity.x, 0, playerRigidbody.velocity.z).magnitude;

        SendSpeed?.Invoke(speed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("BossTrigger")) boss.FightStarted = true;
    }
}
