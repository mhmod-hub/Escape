using UnityEngine;

public class DoorSoundOnMove : MonoBehaviour
{
    [SerializeField] AudioSource source;
    [SerializeField] AudioClip doorClip;
    [SerializeField] float moveThreshold = 5f;   // درجة/ثانية
    [SerializeField] float stopDelay = 0.2f;

    Quaternion lastRot;
    bool moving;
    float stillTimer;

    void Awake()
    {
        lastRot = transform.localRotation;
        if (source == null) source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 1f; // 3D
    }

    void Update()
    {
        float dt = Mathf.Max(Time.deltaTime, 0.0001f);
        float angularSpeed = Quaternion.Angle(lastRot, transform.localRotation) / dt;
        lastRot = transform.localRotation;

        if (angularSpeed > moveThreshold)
        {
            stillTimer = 0f;
            if (!moving)
            {
                moving = true;
                source.PlayOneShot(doorClip);
            }
        }
        else
        {
            stillTimer += Time.deltaTime;
            if (stillTimer > stopDelay) moving = false;
        }
    }
}