using UnityEngine;

[DefaultExecutionOrder(10000)]
[RequireComponent(typeof(SpriteRenderer))]
public class ProjectedSprite : MonoBehaviour
{
    public FieldProjection projection;

    [Min(0.01f)]
    public float visualScale = 1f;

    SpriteRenderer original;
    SpriteRenderer display;

    void Start()
    {
        original = GetComponent<SpriteRenderer>();

        GameObject visual = new GameObject("Projected Visual");
        visual.transform.SetParent(transform, false);

        display = visual.AddComponent<SpriteRenderer>();
        display.sharedMaterial = original.sharedMaterial;
    }

    void LateUpdate()
    {
        if (projection == null)
            projection = FieldProjection.Instance;

        if (projection == null || !projection.Ready)
        {
            original.forceRenderingOff = false;
            display.enabled = false;
            return;
        }

        original.forceRenderingOff = true;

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

    void OnDisable()
    {
        if (original != null)
            original.forceRenderingOff = false;

        if (display != null)
            display.enabled = false;
    }

    void OnDestroy()
    {
        if (display != null)
            Destroy(display.gameObject);
    }
}