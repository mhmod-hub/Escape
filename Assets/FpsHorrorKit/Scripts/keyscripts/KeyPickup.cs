using UnityEngine;

public class KeyPickup : MonoBehaviour, IFuseInteractable
{
    [Header("Door Settings")]
    [Tooltip("اسحب مكون Door System الخاص بضلفة الباب هنا")]
    public MonoBehaviour doorSystemScript;

    [Tooltip("اختياري: اسحب مكون Locked Door Prompt من الباب هنا")]
    public MonoBehaviour lockedPromptScript;

    [Header("UI & Audio")]
    public string promptText = "[E] Pick up Key";
    public AudioClip pickupSound;

    public string GetInteractPrompt()
    {
        return promptText;
    }

    public void Interact()
    {
        if (doorSystemScript != null)
            doorSystemScript.enabled = true;

        if (lockedPromptScript != null)
            lockedPromptScript.enabled = false;

        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        gameObject.SetActive(false);
    }
}