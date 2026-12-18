using UnityEngine;

// Moves a character along a route of waypoints and drives the Animator's
// "Speed" parameter. The Animator uses a 1D blend tree (Idle 0 -> Walk 1.5 -> Run 4),
// so the animation blends smoothly as the speed changes.
// Pattern: walk, walk, run, ... and a short idle pause at every waypoint.
public class NPCWalker : MonoBehaviour
{
    public Transform[] waypoints;
    public float walkSpeed = 1.5f;
    public float runSpeed = 4f;
    public float acceleration = 3f;    // m/s^2, makes the blend visible
    public float turnSpeed = 6f;
    public float waitTime = 2f;        // idle pause at each waypoint
    public int runEvery = 3;           // every 3rd stretch is run

    Animator anim;
    int index;
    int segment;
    float speed;
    float waitTimer;
    Vector3 moveDir = Vector3.forward;

    void Start()
    {
        anim = GetComponentInChildren<Animator>();
        if (anim != null) anim.applyRootMotion = false;
    }

    void Update()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        float target = 0f;

        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;   // standing still -> Idle
        }
        else
        {
            Vector3 to = waypoints[index].position - transform.position;
            to.y = 0f;
            float dist = to.magnitude;

            if (dist < 0.15f)
            {
                index = (index + 1) % waypoints.Length;
                segment++;
                waitTimer = waitTime;
            }
            else
            {
                moveDir = to / dist;
                target = (segment % runEvery == runEvery - 1) ? runSpeed : walkSpeed;
                // slow down in time to stop at the waypoint: v = sqrt(2 a d)
                target = Mathf.Min(target, Mathf.Sqrt(2f * acceleration * dist));

                Quaternion look = Quaternion.LookRotation(moveDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, look, turnSpeed * Time.deltaTime);
            }
        }

        speed = Mathf.MoveTowards(speed, target, acceleration * Time.deltaTime);
        transform.position += moveDir * speed * Time.deltaTime;

        if (anim != null) anim.SetFloat("Speed", speed);
    }
}
