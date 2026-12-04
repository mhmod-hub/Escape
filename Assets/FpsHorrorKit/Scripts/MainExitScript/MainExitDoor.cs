using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainExitDoor : MonoBehaviour, IFuseInteractable
{
    [Header("Door Animation")]
    public Transform doorPivot;
    public Vector3 openRotation = new Vector3(0f, 95f, 0f);
    public bool hideDoorInstead = false;

    [Header("Win Settings")]
    public GameObject winScreenPanel;
    public MonoBehaviour gameTimerScript;
    public MonoBehaviour[] playerScriptsToDisable;
    public float delayBeforeWinScreen = 0.5f;

    [Header("Scene Names")]
    public string mainMenuSceneName = "MainMenu";

    private bool isOpen = false;

    private void Start()
    {
        if (doorPivot == null)
            doorPivot = transform;
    }

    public string GetInteractPrompt()
    {
        if (isOpen) return "";
        return KeyPickup.hasMainDoorKey ? "[E] Unlock & Escape" : "Locked (Find the Key)";
    }

    public void Interact()
    {
        if (isOpen) return;

        if (!KeyPickup.hasMainDoorKey)
        {
            Debug.Log("The main door is locked!");
            return;
        }

        isOpen = true;
        StartCoroutine(OpenAndWinRoutine());
    }

    private IEnumerator OpenAndWinRoutine()
    {
        // إيقاف التايمر فوراً بمجرد فتح الباب
        if (gameTimerScript != null)
            gameTimerScript.enabled = false;

        if (hideDoorInstead && doorPivot != null)
        {
            doorPivot.gameObject.SetActive(false);
        }
        else if (doorPivot != null && openRotation != Vector3.zero)
        {
            Quaternion startRot = doorPivot.localRotation;
            Quaternion targetRot = startRot * Quaternion.Euler(openRotation);
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * 2f;
                doorPivot.localRotation = Quaternion.Slerp(startRot, targetRot, t);
                yield return null;
            }
        }

        yield return new WaitForSeconds(delayBeforeWinScreen);

        if (winScreenPanel != null)
            winScreenPanel.SetActive(true);

        if (playerScriptsToDisable != null)
        {
            foreach (var script in playerScriptsToDisable)
            {
                if (script != null) script.enabled = false;
            }
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        KeyPickup.hasMainDoorKey = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        KeyPickup.hasMainDoorKey = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}