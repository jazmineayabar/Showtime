using UnityEngine;

// Stores drill dots and controls NPC movement and directional animations.
public class DrillMarcher : MonoBehaviour
{
    public bool isPlayer;

    // Starting position followed by the destination for each of three moves.
    public Vector2[] dots = new Vector2[4];

    [SerializeField] private Animator animator;

    // Begin with all movement animations turned off.
    public void Start()
    {
        animator.SetBool("Forward", false);
        animator.SetBool("Right", false);
        animator.SetBool("Left", false);
    }

    // Return this marcher to its starting drill dot.
    public void PlaceAtStart()
    {
        transform.position = ToWorld(dots[0]);
    }

    // Calculate the planned position between two dots using move progress.
    public Vector2 ExpectedPosition(int moveIndex, float progress)
    {
        return Vector2.Lerp(
            dots[moveIndex],
            dots[moveIndex + 1],
            progress
        );
    }

    // Move NPCs along the drill; the player uses separate movement controls.
    public void ApplyMove(int moveIndex, float progress)
    {
        if (isPlayer)
            return;

        Vector2 currentPosition = transform.position;
        Vector2 targetPosition = ExpectedPosition(moveIndex, progress);

        transform.position =
            ToWorld(ExpectedPosition(moveIndex, progress));

        // Select animation directions based on displacement this frame.
        Vector2 direction = targetPosition - currentPosition;

        animator.SetBool("Forward", direction.y > 0.01f);
        animator.SetBool("Right", direction.x > 0.01f);
        animator.SetBool("Left", direction.x < -0.01f);
    }

    // Convert a 2D drill coordinate to a position on the gameplay plane.
    Vector3 ToWorld(Vector2 dot)
    {
        return new Vector3(dot.x, dot.y, 0);
    }
}