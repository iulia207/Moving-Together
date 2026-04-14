using Unity.Netcode;
using UnityEngine;
using TMPro;

public class PlayerMovement : NetworkBehaviour
{
    [SerializeField] Transform playerCamera;
    [SerializeField][Range(0.0f, 0.5f)] float mouseSmoothTime = 0.03f;
    [SerializeField] bool cursorLock = true;
    [SerializeField] float mouseSensitivity = 3.5f;
    [SerializeField] float Speed = 6.0f;
    [SerializeField] float cruiseSpeed = 1.0f;
    [SerializeField] float minSpeed = 0.4f;
    [SerializeField] float maxSpeed = 2.0f;
    [SerializeField][Range(0.0f, 0.5f)] float moveSmoothTime = 0.3f;
    [SerializeField] float gravity = -30f;
    [SerializeField] Transform groundCheck;
    [SerializeField] LayerMask ground;
    [SerializeField] Animator animator;
    [SerializeField] private TMP_Text playerNameText;
    
    float velocityY;
    bool isGrounded;
    float cameraCap;
    Vector2 currentMouseDelta;
    Vector2 currentMouseDeltaVelocity;
    CharacterController controller;
    Vector2 currentDir;
    Vector2 currentDirVelocity;

    public bool hasGameStarted = false;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    public override void OnNetworkSpawn()
    {
        if (playerNameText != null)
        {
            playerNameText.text = $"Player_{OwnerClientId + 1}";
        }
        if (!IsOwner)
        {
            controller.enabled = false; 

            playerCamera.gameObject.SetActive(false);
            if (playerCamera.TryGetComponent<AudioListener>(out var listener)) 
            {
                listener.enabled = false;
            }
        }
        else
        {
            controller.enabled = false;
            if (GameHandler.Instance != null)
            {
                transform.position = GameHandler.Instance.GetSpawnPosition(OwnerClientId);
            }
            controller.enabled = true;
        }
    }

    void Update()
    {
        if (!hasGameStarted)
        {
            if (animator != null) animator.SetBool("IsWalking", false);
        }
        else
        {
            if (animator != null) animator.SetBool("IsWalking", true);
        }
        
        if (!IsOwner) return;
        
        if (GameHandler.Instance == null || !GameHandler.Instance.IsGamePlaying())
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            
            if (Input.GetKeyDown(KeyCode.Space))
            {
                GameHandler.Instance.SetLocalPlayerReady();
            }
            
            return;
        }

        if (cursorLock)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        UpdateMouse();
        UpdateMove();
    }

    void UpdateMouse()
    {
        Vector2 targetMouseDelta = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
        currentMouseDelta = Vector2.SmoothDamp(currentMouseDelta, targetMouseDelta, ref currentMouseDeltaVelocity, mouseSmoothTime);
        cameraCap -= currentMouseDelta.y * mouseSensitivity;
        cameraCap = Mathf.Clamp(cameraCap, -90.0f, 90.0f);
        playerCamera.localEulerAngles = Vector3.right * cameraCap;
        transform.Rotate(Vector3.up * currentMouseDelta.x * mouseSensitivity);
    }

    void UpdateMove()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, 0.2f, ground);

        float inputX = Input.GetAxisRaw("Horizontal");
        float inputY = Input.GetAxisRaw("Vertical");

        float forwardSpeed;
        if (inputY > 0)
        {
            forwardSpeed = Mathf.Lerp(cruiseSpeed, maxSpeed, inputY);
        }
        else
        {
            forwardSpeed = Mathf.Lerp(cruiseSpeed, minSpeed, -inputY);
        }

        Vector2 targetDir = new Vector2(inputX, forwardSpeed);
        currentDir = Vector2.SmoothDamp(currentDir, targetDir, ref currentDirVelocity, moveSmoothTime);

        if (isGrounded && velocityY < 0)
        {
            velocityY = -2f;
        }
        velocityY += gravity * Time.deltaTime;

        Vector3 moveVelocity = (transform.forward * currentDir.y + transform.right * currentDir.x) * Speed;

        if (TeamTetherManager.Instance != null)
        {
            Vector3 groupCenter = TeamTetherManager.Instance.GetCenter();
            Vector3 intendedNextPosition = transform.position + (moveVelocity * Time.deltaTime);
            
            Vector2 nextPos2D = new Vector2(intendedNextPosition.x, intendedNextPosition.z);
            Vector2 center2D = new Vector2(groupCenter.x, groupCenter.z);
            Vector2 currentPos2D = new Vector2(transform.position.x, transform.position.z);
            
            float nextDistance = Vector2.Distance(nextPos2D, center2D);
            float currentDistance = Vector2.Distance(currentPos2D, center2D);

            if (nextDistance > TeamTetherManager.Instance.maxTetherRadius)
            {
                if (nextDistance > currentDistance)
                {
                    moveVelocity = Vector3.zero; 
                    currentDir = Vector2.zero; 
                }
            }
        }

        controller.Move((moveVelocity + Vector3.up * velocityY) * Time.deltaTime);
    }
}