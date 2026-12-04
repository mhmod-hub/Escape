using UnityEngine;

public class BarricadePlank : MonoBehaviour, IFuseInteractable
{
    public BarricadeDoorController barricadeController;
    public string withCrowbarPrompt = "[E] Remove Plank";
    public string noCrowbarPrompt = "Requires Crowbar";

    private void Start()
    {
        if (barricadeController == null)
            barricadeController = GetComponentInParent<BarricadeDoorController>();
    }

    public string GetInteractPrompt()
    {
        if (barricadeController != null && barricadeController.HasCrowbarEquipped())
            return withCrowbarPrompt;

        return noCrowbarPrompt;
    }

    public void Interact()
    {
        if (barricadeController == null || !barricadeController.HasCrowbarEquipped())
            return;

        barricadeController.RemoveOnePlank(gameObject);
    }
}