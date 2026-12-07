using UnityEngine;
using UnityEngine.SceneManagement;
using StarterAssets;

public class DeathHandler : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Drag your DeathScreenPanel here.")]
    [SerializeField] private GameObject deathScreenPanel;

    [Tooltip("Drag ReticleCanvas here so it turns off on death.")]
    [SerializeField] private GameObject reticleCanvas;

    [Tooltip("Drag ImpactUI here so it turns off on death.")]
    [SerializeField] private GameObject impactUI;

    private FirstPersonController fpsController;
    private Weapon weaponScript;

    private void Awake()
    {
        fpsController = GetComponent<FirstPersonController>();
        weaponScript = GetComponentInChildren<Weapon>();
    }

    private void Start()
    {
        if (deathScreenPanel != null)
        {
            deathScreenPanel.SetActive(false);
        }

        if (reticleCanvas != null)
        {
            reticleCanvas.SetActive(true);
        }

        if (impactUI != null)
        {
            impactUI.SetActive(true);
        }

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void HandleDeath()
    {
        if (deathScreenPanel != null)
        {
            deathScreenPanel.SetActive(true);
        }

        if (reticleCanvas != null)
        {
            reticleCanvas.SetActive(false);
        }

        if (impactUI != null)
        {
            impactUI.SetActive(false);
        }

        Time.timeScale = 0f;

        if (fpsController != null) fpsController.enabled = false;
        if (weaponScript != null) weaponScript.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}