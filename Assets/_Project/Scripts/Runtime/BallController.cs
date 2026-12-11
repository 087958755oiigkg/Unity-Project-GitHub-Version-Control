using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace RollABall
{
    /// <summary>
    /// 玩家球體：讀取 Gameplay/Move 輸入施加推力，並管理分數、收集音效與勝利狀態。
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class BallController : MonoBehaviour
    {
        [Tooltip("指派 GameInput.inputactions 裡的 Gameplay/Move。")]
        [SerializeField] private InputActionReference moveAction;

        [Tooltip("推力大小，預設 10。")]
        [SerializeField] private float speed = 10f;

        [Tooltip("顯示分數的 UI Text。")]
        [SerializeField] private Text scoreText;

        [Tooltip("勝利面板 WinPanel：遊戲開始時隱藏，收集完所有 Pickup 後顯示。")]
        [FormerlySerializedAs("winText")]
        [SerializeField] private GameObject winPanel;

        [Tooltip("播放收集音效的 AudioSource，放在 Player 上；Play On Awake、Loop 關閉，Spatial Blend = 0。")]
        [SerializeField] private AudioSource audioSource;

        [Tooltip("收集 PickUp 時播放的音效。")]
        [SerializeField] private AudioClip collectSound;

        [Tooltip("勝利時播放一次的音效，由同一個 AudioSource 播放。")]
        [SerializeField] private AudioClip winSound;

        private const string PickUpTag = "PickUp";

        private Rigidbody rb;
        private Vector2 moveInput;
        private int score;
        private int totalPickups;
        private bool isGameWon = false;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
        }

        private void OnEnable()
        {
            if (moveAction == null) return;
            moveAction.action.performed += OnMove;
            moveAction.action.canceled += OnMove;
            moveAction.action.Enable();
        }

        private void OnDisable()
        {
            if (moveAction == null) return;
            moveAction.action.performed -= OnMove;
            moveAction.action.canceled -= OnMove;
            moveAction.action.Disable();
            moveInput = Vector2.zero;
        }

        private void Start()
        {
            totalPickups = FindObjectsByType<Pickup>(FindObjectsSortMode.None).Length;
            UpdateScore();
            if (winPanel != null) winPanel.SetActive(false);
        }

        private void OnMove(InputAction.CallbackContext context)
        {
            moveInput = context.ReadValue<Vector2>();
        }

        private void FixedUpdate()
        {
            rb.AddForce(new Vector3(moveInput.x, 0f, moveInput.y) * speed);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag(PickUpTag)) return;

            // AudioSource 在 Player 上，收集物停用後聲音仍會播完。
            if (audioSource != null && collectSound != null)
            {
                audioSource.PlayOneShot(collectSound);
            }

            other.gameObject.SetActive(false);
            CollectPickup();
        }

        private void CollectPickup()
        {
            score++;
            UpdateScore();
            if (!isGameWon && score >= totalPickups)
            {
                WinGame();
            }
        }

        // 勝利事件只執行一次：isGameWon 設為 true 後不會再進入，勝利音效也只播放一次。
        private void WinGame()
        {
            isGameWon = true;

            if (audioSource != null && winSound != null)
            {
                audioSource.PlayOneShot(winSound);
            }

            if (winPanel != null) winPanel.SetActive(true);
        }

        private void UpdateScore()
        {
            if (scoreText != null) scoreText.text = "Score: " + score;
        }
    }
}
