using UnityEngine;
using UnityEngine.Events;

public class BarricadeDoorController : MonoBehaviour
{
    [Header("Crowbar Reference")]
    [Tooltip("اسحب مجسم الـ Crowbar الموجود في يد اللاعب هنا")]
    public GameObject crowbarInHand;

    [Header("Planks Settings")]
    public int totalPlanks = 3;
    private int removedPlanks = 0;

    [Header("Drag To Open Door Settings")]
    [Tooltip("اسحب سكريبت Drag To Open الخاص بالباب هنا بعد إزالة علامة الصح منه ليبدأ مقفلاً")]
    public MonoBehaviour dragDoorScript;
    [Tooltip("اختياري: اسحب Rigidbody الباب هنا إذا كان يعتمد على الفيزياء")]
    public Rigidbody doorRigidbody;

    [Header("Audio (Optional)")]
    public AudioSource pryPlankSound;

    [Header("Extra Unlock Events (Optional)")]
    public UnityEvent onAllPlanksRemoved;

    public bool HasCrowbarEquipped()
    {
        return crowbarInHand != null && crowbarInHand.activeInHierarchy;
    }

    public void RemoveOnePlank(GameObject plankObj)
    {
        if (pryPlankSound != null)
            AudioSource.PlayClipAtPoint(pryPlankSound.clip, plankObj.transform.position);

        plankObj.SetActive(false);
        removedPlanks++;

        if (removedPlanks >= totalPlanks)
        {
            CompleteBarricadeRemoval();
        }
    }

    private void CompleteBarricadeRemoval()
    {
        // إخفاء الـ Crowbar من يد اللاعب بعد خلع الخشبة الثالثة
        if (crowbarInHand != null)
            crowbarInHand.SetActive(false);

        // تفعيل سكريبت Drag To Open ليصبح الباب قابلاً للفتح
        if (dragDoorScript != null)
            dragDoorScript.enabled = true;

        // فك تجميد الفيزياء إذا كان الباب يعتمد عليها
        if (doorRigidbody != null)
            doorRigidbody.isKinematic = false;

        onAllPlanksRemoved?.Invoke();
    }
}