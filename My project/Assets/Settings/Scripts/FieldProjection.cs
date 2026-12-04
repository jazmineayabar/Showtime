using UnityEngine;

// Maps flat field coordinates in yards onto the angled field artwork.
// Gameplay and scoring retain the original coordinates.
public class FieldProjection : MonoBehaviour
{
    // Allows generated note sprites to find the scene's projection.
    public static FieldProjection Instance { get; private set; }

    // Artwork positions where the goal lines meet the sidelines.
    public Transform frontLeft;
    public Transform frontRight;
    public Transform backLeft;
    public Transform backRight;

    public bool Ready =>
        frontLeft != null &&
        frontRight != null &&
        backLeft != null &&
        backRight != null;

    // Register this projection for other scripts to access.
    void Awake()
    {
        Instance = this;
    }

    // Clear the shared reference when this projection is destroyed.
    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    // Convert a gameplay position into its corresponding visual position.
    // Return the original position if the projection cannot be calculated.
    public Vector3 Project(Vector3 fieldPosition)
    {
        if (!Ready)
            return fieldPosition;

        // Normalize the 100-by-53.33-yard playing area to a unit square.
        float u = (fieldPosition.x + 50f) / 100f;
        float v = (fieldPosition.y + 26.665f) / 53.33f;

        Vector2 p0 = frontLeft.position;
        Vector2 p1 = frontRight.position;
        Vector2 p2 = backRight.position;
        Vector2 p3 = backLeft.position;

        // Calculate corner differences for the perspective transform.
        float dx1 = p1.x - p2.x;
        float dx2 = p3.x - p2.x;
        float dx3 = p0.x - p1.x + p2.x - p3.x;

        float dy1 = p1.y - p2.y;
        float dy2 = p3.y - p2.y;
        float dy3 = p0.y - p1.y + p2.y - p3.y;

        // These remain zero when the corners form a parallelogram.
        float g = 0f;
        float h = 0f;

        if (Mathf.Abs(dx3) + Mathf.Abs(dy3) > 0.00001f)
        {
            float determinant = dx1 * dy2 - dx2 * dy1;

            // Avoid dividing by zero for a degenerate corner arrangement.
            if (Mathf.Abs(determinant) < 0.00001f)
                return fieldPosition;

            g = (dx3 * dy2 - dx2 * dy3) / determinant;
            h = (dx1 * dy3 - dx3 * dy1) / determinant;
        }

        // Calculate the remaining horizontal and vertical coefficients.
        float a = p1.x - p0.x + g * p1.x;
        float b = p3.x - p0.x + h * p3.x;

        float d = p1.y - p0.y + g * p1.y;
        float e = p3.y - p0.y + h * p3.y;

        float denominator = g * u + h * v + 1f;

        if (Mathf.Abs(denominator) < 0.00001f)
            return fieldPosition;

        // Apply perspective division and keep the visual on the 2D plane.
        return new Vector3(
            (a * u + b * v + p0.x) / denominator,
            (d * u + e * v + p0.y) / denominator,
            0f
        );
    }
}