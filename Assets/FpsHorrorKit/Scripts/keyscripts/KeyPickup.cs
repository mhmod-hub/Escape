using UnityEngine;

public class KeyPickup : MonoBehaviour, IFuseInteractable
{
    public static bool hasMainDoorKey = false;

    [Header("Key Type")]
    [Tooltip("فعّل هذا الخيار إذا كان هذا هو مفتاح الباب الرئيسي للخروج")]
    public bool isMainDoorKey = true;

    [Header("Door Settings (For Standard Doors)")]
    [Tooltip("اسحب مكون Door System الخاص بضلفة الباب هنا")]
    public MonoBehaviour doorSystemScript;

    [Tooltip("اختياري: اسحب مكون Locked Door Prompt من الباب هنا")]
    public MonoBehaviour lockedPromptScript;

    [Header("UI & Audio")]
    public string promptText = "[E] Pick up Key";
    public AudioClip pickupSound;

    private void Awake()
    {
        if (isMainDoorKey)
            hasMainDoorKey = false;
    }

    public string GetInteractPrompt()
    {
        return promptText;
    }

    public void Interact()
    {
        if (isMainDoorKey)
            hasMainDoorKey = true;

        if (doorSystemScript != null)
            doorSystemScript.enabled = true;

        if (lockedPromptScript != null)
            lockedPromptScript.enabled = false;

        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        gameObject.SetActive(false);
    }
}