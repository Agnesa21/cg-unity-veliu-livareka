using UnityEngine;

/// Physics exhibit: drops a new ball every few seconds.
/// Each ball gets a Rigidbody (so gravity pulls it down) and a small
/// random sideways push (a force), then is removed after a while.
public class BallSpawner : MonoBehaviour
{
    [SerializeField] private float spawnInterval = 1.5f;   // seconds between balls
    [SerializeField] private float ballSize = 0.3f;
    [SerializeField] private float sidewaysPush = 0.6f;    // strength of the random impulse
    [SerializeField] private float ballLifetime = 10f;     // seconds before a ball is removed
    [SerializeField] private Material ballMaterial;        // optional: material for the balls

    private float timer;
    private static Material defaultBallMaterial;   // URP material for builds (the built-in default is not included)

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnBall();
        }
    }

    private void SpawnBall()
    {
        // CreatePrimitive makes a sphere that already has a SphereCollider
        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "PhysicsBall";
        ball.transform.position = transform.position;
        ball.transform.localScale = Vector3.one * ballSize;
        if (ballMaterial == null)
        {
            if (defaultBallMaterial == null)
                defaultBallMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            ballMaterial = defaultBallMaterial;
        }
        ball.GetComponent<Renderer>().material = ballMaterial;

        // Rigidbody = the object is simulated by the physics engine (gravity, collisions)
        Rigidbody body = ball.AddComponent<Rigidbody>();
        body.mass = 0.5f;

        // A bouncy physics material so the balls bounce on the ramp and floor
        SphereCollider sphereCollider = ball.GetComponent<SphereCollider>();
        sphereCollider.material = new PhysicsMaterial("Bouncy") { bounciness = 0.6f, bounceCombine = PhysicsMaterialCombine.Maximum };

        // Small random sideways impulse so every ball falls a bit differently
        Vector3 push = new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f)) * sidewaysPush;
        body.AddForce(push, ForceMode.Impulse);

        ball.AddComponent<ImpactFlash>();   // reacts to collision events
        Destroy(ball, ballLifetime);        // clean up so the scene does not fill with balls
    }
}
