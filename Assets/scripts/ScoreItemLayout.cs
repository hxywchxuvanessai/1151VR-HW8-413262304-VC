using UnityEngine;

public class ScoreItemLayout : MonoBehaviour
{
    [SerializeField] private BoxCollider2D[] platforms;
    [SerializeField] private ScoreItem[] items;

    private void Start()
    {
        if (platforms == null || platforms.Length == 0 || System.Array.Exists(platforms, p => p == null))
        {
            var colliders = FindObjectsByType<BoxCollider2D>(FindObjectsSortMode.None);
            platforms = System.Array.FindAll(colliders, p =>
                p.gameObject.scene == gameObject.scene && p.name.StartsWith("Platform")
                && int.TryParse(p.name.Substring(8), out int number) && number >= 3 && number <= 19);
        }

        if (items == null || items.Length == 0 || System.Array.Exists(items, item => item == null))
            items = System.Array.FindAll(FindObjectsByType<ScoreItem>(FindObjectsSortMode.None),
                item => item.gameObject.scene == gameObject.scene);

        for (int i = 0; i < Mathf.Min(items.Length, platforms.Length); i++)
        {
            // Draw without replacement so each platform holds at most one item.
            int pick = Random.Range(i, platforms.Length);
            (platforms[i], platforms[pick]) = (platforms[pick], platforms[i]);
            Bounds surface = platforms[i].bounds;
            ScoreItem item = items[i];
            Bounds sprite = item.GetComponent<SpriteRenderer>().bounds;
            float room = Mathf.Max(0f, surface.extents.x - sprite.extents.x - 0.04f);
            float offset = item.IsHazard
                ? (Random.value < 0.5f ? -room : room)
                : Random.Range(-room, room);
            float clearance = item.IsHazard ? 0f : 0.16f;
            Vector3 shift = new Vector3(surface.center.x + offset - sprite.center.x,
                surface.max.y + clearance - sprite.min.y, 0f);
            item.transform.position += shift;
        }
    }
}
