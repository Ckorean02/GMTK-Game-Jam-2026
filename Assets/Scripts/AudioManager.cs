using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioClip moveSFX;
    [SerializeField] private AudioClip clickSFX;
    [SerializeField] private AudioClip winSFX;
    [SerializeField] private AudioClip loseSFX;

    [SerializeField] private float movePitch = 0.8f;

    private AudioSource audioSource;
    private AudioSource moveAudioSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        DontDestroyOnLoad(this);

        audioSource = GetComponent<AudioSource>();

        moveAudioSource = gameObject.AddComponent<AudioSource>();
        moveAudioSource.playOnAwake = false;
    }

    private void OnEnable()
    {
        DirectionController.OnDirectionClicked += PlayClickSFX;
    }

    private void OnDisable()
    {
        DirectionController.OnDirectionClicked -= PlayClickSFX;
    }

    public void PlayMoveSFX(bool resetting)
    {
        moveAudioSource.pitch = resetting ? 1.0f : movePitch;

        moveAudioSource.PlayOneShot(moveSFX, 0.5f);
    }

    private void PlayClickSFX(Direction obj)
    {
        audioSource.PlayOneShot(clickSFX, 0.5f);
    }

    public void PlayWinSFX()
    {
        audioSource.PlayOneShot(winSFX, 0.5f);
    }

    public void PlayLoseSFX()
    {
        audioSource.PlayOneShot(loseSFX, 0.5f);
    }
}
