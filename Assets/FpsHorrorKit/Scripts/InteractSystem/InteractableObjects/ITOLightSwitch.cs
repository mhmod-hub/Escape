namespace FpsHorrorKit
{
    using System.Collections;
    using UnityEngine;

    public class ITOLightSwitch : MonoBehaviour, IInteractable
    {
        [Header("Light Settings")]
        public GameObject _light;
        public Transform lightSwitchButton;
        public AudioSource switcherAudioSource;
        public bool lightActiveOnAwake = false;

        [Header("Main Breaker Settings")]
        public bool isMainPowerBreaker = false;
        public GameObject flashlightModel;
        public GameObject flashlightSpotLight;

        [Header("Rotation Settings")]
        public float onRotationAngle;
        public float offRotationAngle;
        public float rotationSpeed = 200f;

        [Header("Interact UI")]
        [SerializeField] private string interactText = "Light Open/Close [E]";

        bool isFinished = true;
        private float initialRotationX;

        private void Awake()
        {
            if (lightActiveOnAwake)
            {
                _light.SetActive(true);
                lightSwitchButton.localEulerAngles = new Vector3(onRotationAngle, 0, 0);
            }
            else
            {
                _light.SetActive(false);
                lightSwitchButton.localEulerAngles = new Vector3(offRotationAngle, 0, 0);

                if (isMainPowerBreaker)
                {
                    if (flashlightModel != null) flashlightModel.SetActive(true);
                    if (flashlightSpotLight != null) flashlightSpotLight.SetActive(true);
                }
            }
        }

        private void Start()
        {
            isFinished = true;
            initialRotationX = lightSwitchButton.localEulerAngles.x;
        }

        IEnumerator RotateSwitcher(float targetRotation, float initialRotation)
        {
            isFinished = false;
            if (switcherAudioSource != null) switcherAudioSource.Play();

            float distance = Mathf.Abs(targetRotation - initialRotation);
            float currentRotation = initialRotation;
            float step = 0;

            int multiple = targetRotation > initialRotation ? 1 : -1;

            while (distance > 0.1f)
            {
                step = rotationSpeed * Time.deltaTime;
                distance -= step;

                currentRotation += step * multiple;
                lightSwitchButton.localEulerAngles = new Vector3(currentRotation, 0, 0);
                yield return null;
            }
            lightSwitchButton.localEulerAngles = new Vector3(targetRotation, 0, 0);
            isFinished = true;
        }

        public void Interact()
        {
            if (!isFinished) return;
            if (isMainPowerBreaker && _light.activeSelf) return;

            _light.SetActive(!_light.activeSelf);
            float targetRotation = _light.activeSelf ? onRotationAngle : offRotationAngle;
            float initialRotation = _light.activeSelf ? offRotationAngle : onRotationAngle;

            if (isMainPowerBreaker && _light.activeSelf)
            {
                // تفعيل كل مجموعات اللمبات الفرعية جوه Main_Light غصب عن مفاتيح الأوض
                foreach (Transform child in _light.GetComponentsInChildren<Transform>(true))
                {
                    child.gameObject.SetActive(true);
                }

                if (flashlightModel != null) flashlightModel.SetActive(false);
                if (flashlightSpotLight != null) flashlightSpotLight.SetActive(false);
            }

            StartCoroutine(RotateSwitcher(targetRotation, initialRotation));
        }

        public void Highlight()
        {
            PlayerInteract.Instance.ChangeInteractText(interactText);
        }

        public void HoldInteract() { }
        public void UnHighlight() { }
    }
}