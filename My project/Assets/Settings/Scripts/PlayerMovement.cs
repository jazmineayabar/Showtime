using UnityEngine;
using UnityEngine.InputSystem;

// Handles player movement and animation using the original field coordinates.
public class PlayerMovement : MonoBehaviour
{
    public float speed = 2f;
    public DrillManager drillManager;

    [SerializeField] private Animator animator;

    // Start with movement animations turned off.
    void Start()
    {
        animator.SetBool("Forward", false);
        animator.SetBool("Right", false);
        animator.SetBool("Left", false);
    }

    // Read movement input only while the drill is running.
    void Update()
    {
        if (drillManager == null || !drillManager.IsRunning)
            return;

        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        // Combine WASD inputs into a movement direction.
        Vector2 direction = Vector2.zero;

        if (keyboard.wKey.isPressed)
            direction.y += 1;

        if (keyboard.sKey.isPressed)
            direction.y -= 1;

        if (keyboard.dKey.isPressed)
            direction.x += 1;

        if (keyboard.aKey.isPressed)
            direction.x -= 1;

        // Use the forward animation for both vertical movement directions.
        animator.SetBool(
            "Forward",
            keyboard.wKey.isPressed || keyboard.sKey.isPressed
        );
        animator.SetBool("Right", keyboard.dKey.isPressed);
        animator.SetBool("Left", keyboard.aKey.isPressed);

        // Normalize to prevent faster diagonal movement.
        // Delta time keeps movement speed independent of frame rate.
        Vector3 nextPosition =
            transform.position +
            (Vector3)(direction.normalized * speed * Time.deltaTime);

        // Keep the player inside the 100-by-53.33-yard playing area.
        nextPosition.x = Mathf.Clamp(nextPosition.x, -50f, 50f);
        nextPosition.y = Mathf.Clamp(nextPosition.y, -26.665f, 26.665f);
        nextPosition.z = 0;

        transform.position = nextPosition;
    }
}