using UnityEngine;
using UnityEngine.SceneManagement;
using StarterAssets; // Needed to access FirstPersonController

public class DeathHandler : MonoBehaviour
{
    [Header("UI Reference")]
    [Tooltip("Drag your DeathScreenPanel here.")]
    [SerializeField] private GameObject deathScreenPanel;

    private FirstPersonController fpsController;
    private Weapon weaponScript;

    private void Awake()
    {
        fpsController = GetComponent<FirstPersonController>();
        weaponScript = GetComponentInChildren<Weapon>();
    }

    private void Start()
    {
        // Ensure the death screen is hidden and cursor is locked when starting/restarting
        if (deathScreenPanel != null)
        {
            deathScreenPanel.SetActive(false);
        }

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Call this method from PlayerHealth.cs when health reaches 0
    public void HandleDeath()
    {
        if (deathScreenPanel != null)
        {
            deathScreenPanel.SetActive(true);
        }

        // Stop game time so ghouls stop attacking
        Time.timeScale = 0f;

        // Disable player camera rotation and shooting
        if (fpsController != null) fpsController.enabled = false;
        if (weaponScript != null) weaponScript.enabled = false;

        // Unlock and show the mouse cursor so buttons can be clicked
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        // Unfreeze time before reloading the scene
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();

        // Stops play mode if testing inside the Unity Editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}