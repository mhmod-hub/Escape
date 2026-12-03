using System.Collections;
using UnityEngine;

public class FuseBox : MonoBehaviour, IFuseInteractable
{
    [Header("Fuse Settings")]
    public int requiredFuses = 4;
    public GameObject[] installedFuses;

    [Header("Door Settings")]
    public Transform doorToOpen;
    public float doorOpenAngle = 90f;
    public float doorOpenSpeed = 2f;
    public MonoBehaviour doorLockScript;

    [Header("Audio (Optional)")]
    public AudioSource insertFuseSound;
    public AudioSource doorOpenSound;

    private int carriedFuses = 4;
    private int placedFuses = 0;
    private bool isCompleted = false;

    private void Start()
    {
        if (installedFuses != null)
        {
            foreach (GameObject fuse in installedFuses)
            {
                if (fuse != null) fuse.SetActive(false);
            }
        }
    }

    public void CollectFuse()
    {
        carriedFuses++;
    }

    public string GetInteractPrompt()
    {
        if (isCompleted) return "";

        if (carriedFuses > 0)
            return $"[E] Place Fuse ({placedFuses}/{requiredFuses}) | Carrying: {carriedFuses}";

        return $"Fuse Box ({placedFuses}/{requiredFuses}) - Find Fuses";
    }

    public void Interact()
    {
        if (isCompleted || carriedFuses <= 0) return;

        carriedFuses--;

        if (installedFuses != null && placedFuses < installedFuses.Length && installedFuses[placedFuses] != null)
            installedFuses[placedFuses].SetActive(true);

        placedFuses++;

        if (insertFuseSound != null)
            insertFuseSound.Play();

        if (placedFuses >= requiredFuses)
        {
            isCompleted = true;
            UnlockAndOpenDoor();
        }
    }

    private void UnlockAndOpenDoor()
    {
        if (doorLockScript != null)
            doorLockScript.enabled = true;

        if (doorOpenSound != null)
            doorOpenSound.Play();

        if (doorToOpen != null)
            StartCoroutine(OpenDoorSmoothly());
    }

    private IEnumerator OpenDoorSmoothly()
    {
        Quaternion startRot = doorToOpen.localRotation;
        Quaternion targetRot = startRot * Quaternion.Euler(0f, doorOpenAngle, 0f);
        float elapsed = 0f;

        while (elapsed < 1f)
        {
            elapsed += Time.deltaTime * doorOpenSpeed;
            doorToOpen.localRotation = Quaternion.Slerp(startRot, targetRot, elapsed);
            yield return null;
        }

        doorToOpen.localRotation = targetRot;
    }
}