using UnityEngine;

public class ScoreItem : MonoBehaviour
{
    [SerializeField] private int points = 10;
    [SerializeField] private bool disappearOnTouch = true;
    private bool collected;

    public bool IsHazard => points < 0;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.TryGetComponent<PlayerScore>(out var player))
            return;

        player.AddPoints(points);
        if (IsHazard && player.TryGetComponent<PlayerController>(out var controller))
            controller.PlayHit();

        if (disappearOnTouch)
        {
            collected = true;
            Destroy(gameObject);
        }
    }
}
