using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using StarterAssets;

public class WinHandler : MonoBehaviour
{
    [Header("Win Settings")]
    [Tooltip("Seconds to wait after reaching the top floor before showing the win screen.")]
    [SerializeField] private float winDelay = 20f;

    [Tooltip("Exact name of your Main Menu scene in Build Settings.")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("UI References")]
    [SerializeField] private GameObject winScreenPanel;
    [SerializeField] private GameObject reticleCanvas;
    [SerializeField] private GameObject impactUI;

    private FirstPersonController fpsController;
    private Weapon weaponScript;
    private bool winSequenceStarted = false;

    private void Awake()
    {
        fpsController = GetComponent<FirstPersonController>();
        weaponScript = GetComponentInChildren<Weapon>();
    }

    private void Start()
    {
        if (winScreenPanel != null)
        {
            winScreenPanel.SetActive(false);
        }
    }

    // Call this when the player steps onto the top Terrain floor or when the final elevator stop finishes
    public void StartWinCountdown()
    {
        if (winSequenceStarted) return;
        winSequenceStarted = true;
        StartCoroutine(WinSequenceRoutine());
    }

    private IEnumerator WinSequenceRoutine()
    {
        yield return new WaitForSeconds(winDelay);
        ShowWinScreen();
    }

    private void ShowWinScreen()
    {
        if (winScreenPanel != null) winScreenPanel.SetActive(true);
        if (reticleCanvas != null) reticleCanvas.SetActive(false);
        if (impactUI != null) impactUI.SetActive(false);

        Time.timeScale = 0f;

        if (fpsController != null) fpsController.enabled = false;
        if (weaponScript != null) weaponScript.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}