using UnityEngine;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public interface IFuseInteractable
{
    string GetInteractPrompt();
    void Interact();
}

public class FusePlayerInteractor : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactRange = 3f;
    public TextMeshProUGUI promptText;

    private Camera cam;

    private void Start()
    {
        cam = GetComponent<Camera>();
        if (cam == null) cam = Camera.main;

        if (promptText == null)
            CreateDefaultPromptUI();

        if (promptText != null)
            promptText.text = "";
    }

    private void Update()
    {
        if (cam == null) return;

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
        {
            IFuseInteractable interactable = hit.collider.GetComponentInParent<IFuseInteractable>();
            if (interactable != null)
            {
                if (promptText != null)
                    promptText.text = interactable.GetInteractPrompt();

                if (WasInteractPressed())
                    interactable.Interact();

                return;
            }
        }

        if (promptText != null && promptText.text != "")
            promptText.text = "";
    }

    private bool WasInteractPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }

    private void CreateDefaultPromptUI()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        GameObject textObj = new GameObject("FuseInteractPrompt");
        textObj.transform.SetParent(canvas.transform, false);

        RectTransform rect = textObj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, -60f);
        rect.sizeDelta = new Vector2(500f, 60f);

        promptText = textObj.AddComponent<TextMeshProUGUI>();
        promptText.alignment = TextAlignmentOptions.Center;
        promptText.fontSize = 24f;
        promptText.color = Color.white;
    }
}