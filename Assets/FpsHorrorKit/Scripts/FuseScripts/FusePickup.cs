using UnityEngine;

public class FusePickup : MonoBehaviour, IFuseInteractable
{
    public string promptMessage = "[E] Pick up Fuse";
    public AudioSource pickupSound;

    private FuseBox fuseBox;

    private void Start()
    {
        fuseBox = FindFirstObjectByType<FuseBox>();
    }

    public string GetInteractPrompt()
    {
        return promptMessage;
    }

    public void Interact()
    {
        if (fuseBox != null)
            fuseBox.CollectFuse();

        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound.clip, transform.position);

        gameObject.SetActive(false);
    }
}