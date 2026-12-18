using UnityEngine;

/// Sets up a Particle System as a torch flame from code:
/// particles are born at the bottom, rise up, change colour from yellow to
/// orange to dark smoke, and shrink and fade out at the end of their life.
[RequireComponent(typeof(ParticleSystem))]
public class FireParticles : MonoBehaviour
{
    private void Awake()
    {
        ParticleSystem fire = GetComponent<ParticleSystem>();
        fire.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);   // settings can only change while stopped

        // Main module: how each particle starts
        var main = fire.main;
        main.duration = 1f;
        main.loop = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.6f, 1.2f);   // seconds each particle lives
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 1.5f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.4f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.85f, 0.3f), new Color(1f, 0.4f, 0.05f));
        main.gravityModifier = -0.2f;                                      // negative = particles float upwards
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 300;

        // Emission: how many particles per second
        var emission = fire.emission;
        emission.rateOverTime = 40f;

        // Shape: particles come out of a narrow cone pointing up
        var shape = fire.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 12f;
        shape.radius = 0.12f;

        // Colour over lifetime: yellow -> orange -> dark smoke, fading out
        var colorOverLifetime = fire.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(new Color(1f, 0.9f, 0.4f), 0f),
                    new GradientColorKey(new Color(1f, 0.35f, 0f), 0.5f),
                    new GradientColorKey(new Color(0.2f, 0.2f, 0.2f), 1f) },
            new[] { new GradientAlphaKey(1f, 0f),
                    new GradientAlphaKey(0.8f, 0.5f),
                    new GradientAlphaKey(0f, 1f) });
        colorOverLifetime.color = gradient;

        // Size over lifetime: particles shrink as they rise
        var sizeOverLifetime = fire.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.2f));

        fire.Play();
    }
}
