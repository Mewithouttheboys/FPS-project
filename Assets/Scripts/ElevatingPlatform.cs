using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ElevatingPlatform : MonoBehaviour
{
    public static bool IsPlayerMovementLocked { get; private set; } = false;

    [Serializable]
    public class FloorData
    {
        [Tooltip("Destination point the platform moves to for this step.")]
        public Transform stopPoint;

        [Tooltip("Enemies that must die before moving to this stopPoint.")]
        public List<EnemyHealth> requiredEnemies = new List<EnemyHealth>();
    }

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 3.0f;
    [SerializeField] private float activationDelay = 1.0f;
    [SerializeField] private bool requirePlayerBoarded = true;

    [Header("Status Indicator (Child X)")]
    [Tooltip("Drag your child X GameObject here (works with MeshRenderer, SpriteRenderer, or UI Image).")]
    [SerializeField] private GameObject statusIndicator;
    [SerializeField] private Color lockedColor = Color.red;
    [SerializeField] private Color unlockedColor = Color.green;

    [Header("Unlock Chime Audio")]
    [Tooltip("AudioSource used to play the chime when X turns green (optional; falls back to one on this GameObject).")]
    [SerializeField] private AudioSource chimeAudioSource;
    [Tooltip("Chime sound played when the platform unlocks and X turns green.")]
    [SerializeField] private AudioClip unlockChime;


    [Header("Floor Sequence")]
    [SerializeField] private List<FloorData> floors = new List<FloorData>();

    private int currentFloorIndex = 0;
    private bool isUnlocked = false;
    private bool isMoving = false;
    private bool playerOnPlatform = false;
    private float delayTimer = 0f;

    private Renderer indicatorRenderer;
    private Image indicatorImage;

    private void Awake()
    {
        if (statusIndicator != null)
        {
            indicatorRenderer = statusIndicator.GetComponentInChildren<Renderer>();
            indicatorImage = statusIndicator.GetComponentInChildren<Image>();
        }

        if (chimeAudioSource == null)
        {
            chimeAudioSource = GetComponent<AudioSource>();
        }
    }

    private void Start()
    {
        IsPlayerMovementLocked = false;
        SetIndicatorColor(lockedColor);

        if (floors.Count > 0)
        {
            SetupFloor(0);
        }
    }

    private void SetupFloor(int index)
    {
        if (index >= floors.Count) return;

        currentFloorIndex = index;
        isUnlocked = false;
        isMoving = false;
        UpdateMovementLock();
        SetIndicatorColor(lockedColor);

        FloorData currentFloor = floors[currentFloorIndex];

        foreach (EnemyHealth enemy in currentFloor.requiredEnemies)
        {
            if (enemy != null)
            {
                enemy.OnEnemyDied += HandleEnemyDied;
            }
        }

        if (currentFloor.requiredEnemies.Count == 0)
        {
            UnlockCurrentFloor();
        }
    }


    private void UpdateLastEnemyHighlight()
    {
        if (currentFloorIndex < 0 || currentFloorIndex >= floors.Count) return;

        List<EnemyHealth> remaining = floors[currentFloorIndex].requiredEnemies;

        // First clear highlights on all enemies in this floor's list
        foreach (EnemyHealth enemy in remaining)
        {
            if (enemy != null)
            {
                enemy.SetLastEnemyHighlight(false);
            }
        }

        // If exactly one enemy is left alive on this floor, highlight it through walls
        if (remaining.Count == 1 && remaining[0] != null)
        {
            remaining[0].SetLastEnemyHighlight(true);
        }
    }


    private void HandleEnemyDied(EnemyHealth deadEnemy)
    {
        deadEnemy.OnEnemyDied -= HandleEnemyDied;

        FloorData currentFloor = floors[currentFloorIndex];
        currentFloor.requiredEnemies.Remove(deadEnemy);

        if (currentFloor.requiredEnemies.Count == 0)
        {
            UnlockCurrentFloor();
        }
    }

    private void UnlockCurrentFloor()
    {
        isUnlocked = true;
        delayTimer = activationDelay;
        SetIndicatorColor(unlockedColor);

        if (chimeAudioSource != null && unlockChime != null)
        {
            chimeAudioSource.PlayOneShot(unlockChime);
        }
    }

    private void SetIndicatorColor(Color targetColor)
    {
        if (indicatorRenderer != null)
        {
            // Uses material instance so changing color doesn't permanently edit a shared asset
            indicatorRenderer.material.color = targetColor;
        }

        if (indicatorImage != null)
        {
            indicatorImage.color = targetColor;
        }
    }

    private void FixedUpdate()
    {
        if (!isUnlocked || currentFloorIndex >= floors.Count) return;

        Transform destination = floors[currentFloorIndex].stopPoint;
        if (destination == null) return;

        if (!isMoving)
        {
            if (requirePlayerBoarded && !playerOnPlatform)
            {
                delayTimer = activationDelay;
                return;
            }

            delayTimer -= Time.fixedDeltaTime;
            if (delayTimer <= 0f)
            {
                isMoving = true;
                UpdateMovementLock();
            }
            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            destination.position,
            moveSpeed * Time.fixedDeltaTime
        );

        if (Vector3.Distance(transform.position, destination.position) < 0.01f)
        {
            transform.position = destination.position;
            isMoving = false;
            isUnlocked = false;
            UpdateMovementLock();

            SetupFloor(currentFloorIndex + 1);
        }
    }

    private void UpdateMovementLock()
    {
        IsPlayerMovementLocked = isMoving && playerOnPlatform;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerOnPlatform = true;
            other.transform.SetParent(transform);
            UpdateMovementLock();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerOnPlatform = false;
            other.transform.SetParent(null);
            UpdateMovementLock();
        }
    }

    private void OnDisable()
    {
        IsPlayerMovementLocked = false;
    }
}