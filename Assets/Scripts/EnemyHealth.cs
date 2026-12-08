using System;
using UnityEngine;

// Tracks an enemy's health and whether it's dead.
public class EnemyHealth : MonoBehaviour
{
    public event Action<EnemyHealth> OnEnemyDied;

    // How much damage the enemy can take before it dies.
    [SerializeField] float hitPoints = 100f;
    PlayerHealth target;

    // True once the enemy has died. Other scripts check it through IsDead().
    public bool isDead = false;

    // The enemy's collider, which gets turned off when the enemy dies.
    Collider enemyColl;


    [Header("Last Enemy Highlight")]
    [Tooltip("Child mesh/indicator set to render on top (ZTest Always) when this is the last enemy on the floor.")]
    [SerializeField] private GameObject lastEnemyHighlight;

    private void Start()
    {
        SetLastEnemyHighlight(false);
    }

    public void SetLastEnemyHighlight(bool active)
    {
        if (lastEnemyHighlight != null && !isDead)
        {
            lastEnemyHighlight.SetActive(active);
        }
    }



    // Runs once when the object loads.
    void Awake()
    {
        // Grab the collider on this same GameObject.
        enemyColl = GetComponent<Collider>();
        target = FindAnyObjectByType<PlayerHealth>();
    }

    // Lets other scripts ask whether the enemy is dead.
    public bool IsDead()
    {
        return isDead;
    }

    public void TakeDamage(float damage)
    {
        BroadcastMessage("OnDamageTaken");

        hitPoints -= damage;

        if (hitPoints <= 0)
        {
            print("You're dead!");
            Die();
        }
    }

    private void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;

        if (enemyColl != null)
        {
            enemyColl.enabled = false;
        }

        Animator anim = GetComponent<Animator>();
        if (anim != null)
        {
            anim.SetTrigger("die");
        }

        OnEnemyDied?.Invoke(this);
        Destroy(gameObject);
    }

    // public void AttackHitEvent()
    // {
    //     if (target == null)
    //     {
    //         return;
    //     }

    //     target.TakeDamage(damage);
    // }
}