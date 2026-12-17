using UnityEngine;
using UnityEngine.UI;

public class PlayerScore : MonoBehaviour
{
    [SerializeField] private Text scoreText;
    [SerializeField] private AudioClip collectSound;
    [SerializeField] private AudioClip hurtSound;
    private AudioSource effects;
    private int score;

    private void Awake()
    {
        if (collectSound == null) collectSound = Resources.Load<AudioClip>("gem-gather-stereo");
        if (hurtSound == null) hurtSound = Resources.Load<AudioClip>("playerhurt");
        effects = gameObject.AddComponent<AudioSource>();
        effects.playOnAwake = false;
        effects.spatialBlend = 0f;
        effects.volume = 0.9f;
    }

    private void Start()
    {
        RefreshText();
    }

    public void AddPoints(int amount)
    {
        AudioClip clip = amount > 0 ? collectSound : hurtSound;
        if (amount != 0 && clip != null) effects.PlayOneShot(clip);
        score = Mathf.Max(0, score + amount);
        RefreshText();
    }

    private void RefreshText()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {score}";
    }
}
