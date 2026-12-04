using UnityEngine;

public class LockedDoorPrompt : MonoBehaviour, IFuseInteractable
{
    public string lockedMessage = "Locked (Requires Key)";

    public string GetInteractPrompt()
    {
        return enabled ? lockedMessage : "";
    }

    public void Interact() { }
}