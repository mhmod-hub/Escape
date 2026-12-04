using System.Collections;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class BriefcaseLock : MonoBehaviour, IFuseInteractable
{
    [Header("Password & Wheels")]
    public int[] correctCode = new int[3] { 4, 2, 9 };
    public Transform[] wheels = new Transform[3];
    public Vector3 wheelRotationAxis = Vector3.right;
    public float startingAngleOffset = 0f;

    [Header("Camera Zoom View")]
    public Transform lockViewPoint;
    public float cameraMoveSpeed = 6f;

    [Header("Briefcase Lid & Player Control")]
    public Transform briefcaseLid;
    public Vector3 lidOpenRotation = new Vector3(-95f, 0f, 0f);
    public MonoBehaviour[] playerMovementScripts;
    public GameObject rewardItemInside;

    private int[] currentDigits = new int[3] { 0, 0, 0 };
    private int selectedWheelIndex = 0;
    private bool isInspecting = false;
    private bool isUnlocked = false;

    private Camera mainCam;
    private Transform originalCamParent;
    private Vector3 originalCamLocalPos;
    private Quaternion originalCamLocalRot;

    private void Start()
    {
        mainCam = Camera.main;
        if (rewardItemInside != null)
            rewardItemInside.SetActive(false);
    }

    public string GetInteractPrompt()
    {
        if (isUnlocked || isInspecting) return "";
        return "[E] Inspect Briefcase Lock";
    }

    public void Interact()
    {
        if (isUnlocked || isInspecting) return;
        EnterLockView();
    }

    private void EnterLockView()
    {
        isInspecting = true;
        SetPlayerControl(false);

        if (mainCam != null && lockViewPoint != null)
        {
            originalCamParent = mainCam.transform.parent;
            originalCamLocalPos = mainCam.transform.localPosition;
            originalCamLocalRot = mainCam.transform.localRotation;
            mainCam.transform.SetParent(null);
        }
    }

    private void ExitLockView()
    {
        isInspecting = false;

        if (mainCam != null && originalCamParent != null)
        {
            mainCam.transform.SetParent(originalCamParent);
            mainCam.transform.localPosition = originalCamLocalPos;
            mainCam.transform.localRotation = originalCamLocalRot;
        }

        SetPlayerControl(true);
    }

    private void Update()
    {
        if (!isInspecting || isUnlocked) return;

        if (mainCam != null && lockViewPoint != null)
        {
            mainCam.transform.position = Vector3.Lerp(mainCam.transform.position, lockViewPoint.position, Time.deltaTime * cameraMoveSpeed);
            mainCam.transform.rotation = Quaternion.Slerp(mainCam.transform.rotation, lockViewPoint.rotation, Time.deltaTime * cameraMoveSpeed);
        }

        if (WasKeyPressed(KeyCode.A) || WasKeyPressed(KeyCode.LeftArrow))
            selectedWheelIndex = (selectedWheelIndex + 2) % 3;

        if (WasKeyPressed(KeyCode.D) || WasKeyPressed(KeyCode.RightArrow))
            selectedWheelIndex = (selectedWheelIndex + 1) % 3;

        if (WasKeyPressed(KeyCode.W) || WasKeyPressed(KeyCode.UpArrow))
            RotateWheel(selectedWheelIndex, 1);

        if (WasKeyPressed(KeyCode.S) || WasKeyPressed(KeyCode.DownArrow))
            RotateWheel(selectedWheelIndex, -1);

        if (WasKeyPressed(KeyCode.Escape) || WasKeyPressed(KeyCode.Q))
            ExitLockView();
    }

    private void RotateWheel(int index, int step)
    {
        currentDigits[index] = (currentDigits[index] + step + 10) % 10;

        if (wheels[index] != null)
        {
            float angle = startingAngleOffset + (currentDigits[index] * 36f);
            wheels[index].localRotation = Quaternion.Euler(wheelRotationAxis * angle);
        }

        CheckPassword();
    }

    private void CheckPassword()
    {
        for (int i = 0; i < 3; i++)
        {
            if (currentDigits[i] != correctCode[i]) return;
        }

        isUnlocked = true;
        StartCoroutine(OpenBriefcaseRoutine());
    }

    private IEnumerator OpenBriefcaseRoutine()
    {
        yield return new WaitForSeconds(0.35f);
        ExitLockView();

        if (rewardItemInside != null)
            rewardItemInside.SetActive(true);

        if (briefcaseLid != null)
        {
            Quaternion startRot = briefcaseLid.localRotation;
            Quaternion targetRot = startRot * Quaternion.Euler(lidOpenRotation);
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * 2f;
                briefcaseLid.localRotation = Quaternion.Slerp(startRot, targetRot, t);
                yield return null;
            }
        }

        Collider briefcaseCol = GetComponent<Collider>();
        if (briefcaseCol != null)
            briefcaseCol.enabled = false;
    }

    private void SetPlayerControl(bool state)
    {
        if (playerMovementScripts == null) return;
        foreach (var script in playerMovementScripts)
        {
            if (script != null) script.enabled = state;
        }
    }

    private bool WasKeyPressed(KeyCode key)
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null) return false;
        return key switch
        {
            KeyCode.A => Keyboard.current.aKey.wasPressedThisFrame,
            KeyCode.D => Keyboard.current.dKey.wasPressedThisFrame,
            KeyCode.W => Keyboard.current.wKey.wasPressedThisFrame,
            KeyCode.S => Keyboard.current.sKey.wasPressedThisFrame,
            KeyCode.LeftArrow => Keyboard.current.leftArrowKey.wasPressedThisFrame,
            KeyCode.RightArrow => Keyboard.current.rightArrowKey.wasPressedThisFrame,
            KeyCode.UpArrow => Keyboard.current.upArrowKey.wasPressedThisFrame,
            KeyCode.DownArrow => Keyboard.current.downArrowKey.wasPressedThisFrame,
            KeyCode.Escape => Keyboard.current.escapeKey.wasPressedThisFrame,
            KeyCode.Q => Keyboard.current.qKey.wasPressedThisFrame,
            _ => false
        };
#else
        return Input.GetKeyDown(key);
#endif
    }
}