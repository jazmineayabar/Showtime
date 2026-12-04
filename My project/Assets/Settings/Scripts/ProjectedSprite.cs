using UnityEngine;

// Displays a sprite on the angled field while preserving gameplay coordinates.
// Run after movement, animation, and target updates.
[DefaultExecutionOrder(10000)]
[RequireComponent(typeof(SpriteRenderer))]
public class ProjectedSprite : MonoBehaviour
{
    public FieldProjection projection;

    // Adjust visible size without changing gameplay colliders.
    [Min(0.01f)]
    public float visualScale = 1f;

    SpriteRenderer original;
    SpriteRenderer display;

    // Create a child renderer for the projected visual.
    void Start()
    {
        original = GetComponent<SpriteRenderer>();

        GameObject visual = new GameObject("Projected Visual");
        visual.transform.SetParent(transform, false);

        display = visual.AddComponent<SpriteRenderer>();
        display.sharedMaterial = original.sharedMaterial;
    }

    // Copy appearance changes and project the current gameplay position.
    void LateUpdate()
    {
        // Generated notes can find the projection without an Inspector reference.
        if (projection == null)
            projection = FieldProjection.Instance;

        // Show the original sprite if the field projection is unavailable.
        if (projection == null || !projection.Ready)
        {
            original.forceRenderingOff = false;
            display.enabled = false;
            return;
        }

        // Hide the original rendering while leaving its enabled state intact.
        original.forceRenderingOff = true;

        // Preserve animation frames, note colors, visibility, and draw order.
        display.sprite = original.sprite;
        display.color = original.color;
        display.enabled = original.enabled;

        display.flipX = original.flipX;
        display.flipY = original.flipY;

        display.sortingLayerID = original.sortingLayerID;
        display.sortingOrder = original.sortingOrder;

        display.transform.position =
            projection.Project(transform.position);

        display.transform.localScale =
            Vector3.one * visualScale;
    }

    // Restore the original rendering and hide the copy when disabled.
    void OnDisable()
    {
        if (original != null)
            original.forceRenderingOff = false;

        if (display != null)
            display.enabled = false;
    }

    // Remove the generated visual when this component is destroyed.
    void OnDestroy()
    {
        if (display != null)
            Destroy(display.gameObject);
    }
}