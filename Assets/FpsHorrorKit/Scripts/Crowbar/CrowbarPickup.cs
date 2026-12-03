namespace FpsHorrorKit
{
    using UnityEngine;

    public class CrowbarPickup : MonoBehaviour, IInteractable
    {
        [Tooltip("اسحب هنا الكروبار المخفي اللي جوه Main Camera")]
        public GameObject playerHandCrowbar;
        public AudioSource pickupSound;

        public void Interact()
        {
            if (playerHandCrowbar != null)
            {
                playerHandCrowbar.SetActive(true);
            }

            if (pickupSound != null && pickupSound.clip != null)
            {
                AudioSource.PlayClipAtPoint(pickupSound.clip, transform.position);
            }

            gameObject.SetActive(false);
        }

        public void Highlight()
        {
            PlayerInteract.Instance.ChangeInteractText("Take Crowbar [E]");
        }

        public void HoldInteract() { }
        public void UnHighlight() { }
    }
}