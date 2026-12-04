using UnityEngine;

public class DrillMarcher : MonoBehaviour
{
    public bool isPlayer;

    public Vector2[] dots = new Vector2[4];

    [SerializeField] private Animator animator;

    public void Start(){

        animator.SetBool("Forward", false);
        animator.SetBool("Right", false);
        animator.SetBool("Left", false);
    }


    public void PlaceAtStart()
    {
        transform.position = ToWorld(dots[0]);
    }

    public Vector2 ExpectedPosition(int moveIndex, float progress)
    {
        return Vector2.Lerp(
            dots[moveIndex],
            dots[moveIndex + 1],
            progress
        );
    }

    public void ApplyMove(int moveIndex, float progress)
    {
        if (isPlayer)
            return;

        Vector2 currentPosition = transform.position;
        Vector2 targetPosition = ExpectedPosition(moveIndex, progress);

        transform.position =
            ToWorld(ExpectedPosition(moveIndex, progress));

        Vector2 direction = targetPosition - currentPosition;

        animator.SetBool("Forward", direction.y > 0.01f);
        animator.SetBool("Right", direction.x > 0.01f);
        animator.SetBool("Left", direction.x < -0.01f);
    }

    Vector3 ToWorld(Vector2 dot)
    {
        return new Vector3(dot.x, dot.y, 0);
    }
}