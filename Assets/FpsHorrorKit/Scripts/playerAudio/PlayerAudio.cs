using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerAudio : MonoBehaviour
{
    [SerializeField] AudioSource source;   // لصوت النطة
    [SerializeField] AudioClip walkClip;   // ملف walk
    [SerializeField] AudioClip jumpClip;   // ملف jump
    [SerializeField] float walkPitch = 1f;
    [SerializeField] float sprintPitch = 1.3f;
    [SerializeField] float sprintSpeedThreshold = 4f;
    [SerializeField] float minMoveSpeed = 0.5f;
    [SerializeField] float stopDelay = 0.1f;

    CharacterController cc;
    AudioSource stepSource;
    Vector3 lastPos;
    bool wasGrounded = true;
    float stillTimer;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        lastPos = transform.position;

        // Audio Source مخصوص للمشي، بيتعمل بالكود
        stepSource = gameObject.AddComponent<AudioSource>();
        stepSource.clip = walkClip;
        stepSource.loop = true;
        stepSource.playOnAwake = false;
        stepSource.spatialBlend = 0f;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        Vector3 delta = transform.position - lastPos;
        lastPos = transform.position;

        float dt = Mathf.Max(Time.deltaTime, 0.0001f);
        float horizontalSpeed = new Vector3(delta.x, 0f, delta.z).magnitude / dt;
        float verticalSpeed = delta.y / dt;
        bool grounded = cc.isGrounded;

        // النطة
        if (wasGrounded && !grounded && verticalSpeed > 0.5f && jumpClip != null && source != null)
            source.PlayOneShot(jumpClip);
        wasGrounded = grounded;

        // المشي
        bool moving = grounded && horizontalSpeed > minMoveSpeed;

        if (moving)
        {
            stillTimer = 0f;
            stepSource.pitch = horizontalSpeed > sprintSpeedThreshold ? sprintPitch : walkPitch;
            if (!stepSource.isPlaying && walkClip != null) stepSource.Play();
        }
        else
        {
            stillTimer += Time.deltaTime;
            if (stillTimer > stopDelay && stepSource.isPlaying) stepSource.Stop();
        }
    }
}