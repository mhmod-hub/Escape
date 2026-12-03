using UnityEngine;

public class DoorSound : MonoBehaviour
{
    [SerializeField] AudioSource source;
    [SerializeField] AudioClip doorClip;      // ملف door
    [SerializeField] float moveThreshold = 5f;  // درجة/ثانية
    [SerializeField] float stopDelay = 0.15f;
    [SerializeField] float maxAngularSpeed = 60f; // السرعة اللي عندها الصوت يوصل أعلى مستوى
    [SerializeField] float maxVolume = 1f;

    Quaternion lastRot;
    float stillTimer;

    void Awake()
    {
        lastRot = transform.localRotation;
        if (source == null) source = GetComponent<AudioSource>();
        source.clip = doorClip;
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 1f;   // 3D
    }

    void Update()
    {
        float dt = Mathf.Max(Time.deltaTime, 0.0001f);
        float angularSpeed = Quaternion.Angle(lastRot, transform.localRotation) / dt;
        lastRot = transform.localRotation;

        if (angularSpeed > moveThreshold)
        {
            stillTimer = 0f;
            source.volume = Mathf.Clamp01(angularSpeed / maxAngularSpeed) * maxVolume;
            if (!source.isPlaying) source.Play();
        }
        else
        {
            stillTimer += Time.deltaTime;
            if (stillTimer > stopDelay && source.isPlaying) source.Stop();
        }
    }
}