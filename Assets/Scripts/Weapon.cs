using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

// Handles shooting by casting an invisible ray from the camera and checking what it hits.
public class Weapon : MonoBehaviour
{
    // The camera the raycast is fired from. Drag the Main Camera here, not the WeaponsCamera.
    [SerializeField] Camera FPCamera;
    // How far the raycast can reach, in Unity units (meters).
    [SerializeField] float range = 100f;
    // How long the gun must wait between shots (in seconds). It's a fixed setting that you adjust in the Inspector.
    [SerializeField] float shotCooldown = 0.5f;
    // Toggle between semi-auto (click per shot) and full-auto (hold to fire).
    [SerializeField] private bool isFullAuto = false;
    // The Input System action that listens for the fire button.
    InputAction shootAction;
    // A timer that adds shotCooldown when it starts.
    float nextShotTime = 0f;
    // Every layer except Weapons, so the gun's own colliders never block a shot.
    int shootMask;

    [SerializeField] private AmmoType ammoType;
    [SerializeField] private Ammo ammo;

    [SerializeField] private float damage = 30f;

    [SerializeField] private ParticleSystem muzzleFlash;

    [SerializeField] private GameObject hitEffect;

    [SerializeField] float hitEffectLifetime = 0.1f;

    [SerializeField] TextMeshProUGUI ammoText;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [Tooltip("Add up to 3 audio clips; one is chosen at random each shot.")]
    [SerializeField] private AudioClip[] shootSounds = new AudioClip[3];
    [SerializeField] private AudioClip emptySound;
    [SerializeField] [Range(0.8f, 1.2f)] private float minPitch = 0.95f;
    [SerializeField] [Range(0.8f, 1.2f)] private float maxPitch = 1.05f;

    // Runs once when the object loads.
    void Awake()
    {
        // The ~ flips the Weapons mask so it means "every layer except Weapons".
        shootMask = ~LayerMask.GetMask("Weapons");

        // Create the fire action and bind it to the left mouse button and the gamepad right trigger.
        shootAction = new InputAction("Shoot", InputActionType.Button);
        shootAction.AddBinding("<Mouse>/leftButton");
        shootAction.AddBinding("<Gamepad>/rightTrigger");

        // A prefab can't hold a reference to the Main Camera, so find it here if the slot is empty.
        if (FPCamera == null)
        {
            FPCamera = Camera.main;
        }

        // Grab an AudioSource on this weapon or a child if one wasn't dragged in.
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = GetComponentInChildren<AudioSource>();
            }
        }
    }

    // Runs each time the object is turned on. An input action does nothing until it's enabled.
    void OnEnable()
    {
        shootAction.Enable();
    }

    // Runs each time the object is turned off, such as when the player switches weapons.
    void OnDisable()
    {
        shootAction.Disable();
    }

    // Runs when the object is removed. Dispose() releases the resources the input action holds.
    void OnDestroy()
    {
        shootAction.Dispose();
    }

    // Runs once per frame.
    void Update()
    {
        bool wantsToFire = isFullAuto
            ? shootAction.IsPressed()
            : shootAction.WasPressedThisFrame();

        if (wantsToFire && Time.time >= nextShotTime)
        {
            nextShotTime = Time.time + shotCooldown;
            Shoot();
        }
    }

    // Everything that happens when the gun fires.
    void Shoot()
    {
        // Integrate ammo system
        if (ammo != null && ammo.GetCurrentAmmo(ammoType) > 0)
        {
            ProcessRaycast();

            // Muzzle flash effect
            PlayMuzzleFlash();

            // Gunfire sound
            PlayShootSound();

            ammo.ReduceCurrentAmmo(ammoType);
            DisplayAmmo();
        }
        else
        {
            PlayEmptySound();
        }
    }

    // Fires the raycast and reports what it hits.
    void ProcessRaycast()
    {
        // A RaycastHit stores what the ray hit (transform), where (point), and which way the surface faces (normal).
        RaycastHit hit;

        // Four of the Raycast parameters: where from, which direction, what we hit, how far.
        // "out hit" fills in our RaycastHit. The mask skips the Weapons layer, and Ignore keeps trigger colliders such as pickups from blocking shots.
        if (Physics.Raycast(FPCamera.transform.position, FPCamera.transform.forward, out hit, range, shootMask, QueryTriggerInteraction.Ignore))
        {
            print("I hit this: " + hit.transform.name);
            // Damage the target (added in the tutorial)
            EnemyHealth target = hit.transform.GetComponentInParent<EnemyHealth>();

            CreateImpact(hit);

            if (target == null)
            {
                return;
            }

            target.TakeDamage(damage);
        }
    }

    private void PlayMuzzleFlash()
    {
        if (muzzleFlash != null)
        {
            muzzleFlash.Play();
        }
    }

    private void PlayShootSound()
    {
        if (audioSource == null || shootSounds == null || shootSounds.Length == 0)
        {
            return;
        }

        // Collect only assigned (non-null) clips so empty slots never get picked
        List<AudioClip> validClips = new List<AudioClip>();
        foreach (AudioClip clip in shootSounds)
        {
            if (clip != null)
            {
                validClips.Add(clip);
            }
        }

        if (validClips.Count > 0)
        {
            AudioClip chosenClip = validClips[Random.Range(0, validClips.Count)];
            audioSource.pitch = Random.Range(minPitch, maxPitch);
            audioSource.PlayOneShot(chosenClip);
        }
    }

    private void PlayEmptySound()
    {
        if (audioSource != null && emptySound != null)
        {
            audioSource.pitch = 1f;
            audioSource.PlayOneShot(emptySound);
        }
    }

    private void CreateImpact(RaycastHit hit)
    {
        if (hitEffect != null)
        {
            GameObject impact = Instantiate(hitEffect, hit.point, Quaternion.LookRotation(hit.normal));
            Destroy(impact, hitEffectLifetime);
        }
    }

    private void DisplayAmmo()
    {
        if (ammo != null && ammoText != null)
        {
            int currentAmmo = ammo.GetCurrentAmmo(ammoType);
            ammoText.text = currentAmmo.ToString();
        }
    }
}