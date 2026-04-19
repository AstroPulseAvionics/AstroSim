using UnityEngine;
using System;

[ExecuteAlways]
[RequireComponent(typeof(LineRenderer))]
public class OrbitPathDisplay : MonoBehaviour
{
    public OrbitalPhysics orbitalPhysics;
    public Satellite virtualBody;
    public GameObject CollisionMarker;
    public int numSteps = 1000;
    public int drawStepInterval = 100000;
    private Vector3 lastPosition;
    private Vector3 lastInitialVelocity;
    private bool stalePath = true;
    private Vector3[] drawPoints = new Vector3[0];
    private int stepCounter = 0;
    private bool hasCollided = false;
    private float virtualBodySimulatedTime_s;
    [SerializeField] private float predictedMinAltitude_m;
    [SerializeField] private float predictedMaxAltitude_m;
    [SerializeField] private bool predictedWillCollide;
    [SerializeField] private float predictedTimeToCollision_s = -1f;
    public bool newThrust = false;

    public float PredictedMinAltitude_m => predictedMinAltitude_m;
    public float PredictedMaxAltitude_m => predictedMaxAltitude_m;
    public bool PredictedWillCollide => predictedWillCollide;
    public float PredictedTimeToCollisionSeconds => predictedTimeToCollision_s;

    LineRenderer lr;

    void Awake()
    {
        AssignLR();
    }

    void Start()
    {
        ResetVirtualBody();
        if (CollisionMarker != null)
            CollisionMarker.transform.position = new Vector3(0, 0, 0);
        CreatePath();
    }

    public void OnValidate()
    {
        stalePath = true;
    }

    void FixedUpdate()
    {
        if (orbitalPhysics == null || orbitalPhysics.satellite == null || virtualBody == null)
            return;

        if (!Application.isPlaying && (lastPosition != orbitalPhysics.satellite.transform.position || lastInitialVelocity != orbitalPhysics.satellite.initialVelocity_mps))
        {
            stalePath = true;
            lastPosition = orbitalPhysics.satellite.transform.position;
            lastInitialVelocity = orbitalPhysics.satellite.initialVelocity_mps;
        }

        if (stalePath || OrbitalPhysics.newThrust)
        {
            RecomputePath();
            OrbitalPhysics.newThrust = false;
        }
        else
        {
            UpdatePath();
        }
    }

    void CreatePath()
    {
        if (orbitalPhysics == null || orbitalPhysics.satellite == null || virtualBody == null)
            return;

        int effectiveDrawStepInterval = Mathf.Max(1, drawStepInterval);
        hasCollided = false;
        int stepsToSimulate = GetStepBudgetForPath();
        int drawCount = Mathf.Max(1, Mathf.CeilToInt((float)stepsToSimulate / effectiveDrawStepInterval));
        System.Array.Resize(ref drawPoints, drawCount);
        ResetVirtualBody();

        float startAltitude_m = (virtualBody.position - orbitalPhysics.earth.transform.position).magnitude - orbitalPhysics.earth.radius_m;
        predictedMinAltitude_m = startAltitude_m;
        predictedMaxAltitude_m = startAltitude_m;
        predictedWillCollide = false;
        predictedTimeToCollision_s = -1f;

        stepCounter = 0;

        // Simulate
        for (int step = 0; step < stepsToSimulate; step++)
        {
            // Update velocity
            Vector3 acceleration = orbitalPhysics.CalculateAcceleration(virtualBody, virtualBodySimulatedTime_s);

            virtualBody.UpdateVelocity(orbitalPhysics.timeStep * acceleration);
            // Update position
            virtualBody.UpdatePosition(orbitalPhysics.timeStep);
            virtualBodySimulatedTime_s += orbitalPhysics.timeStep;

            // Only draw every few steps to save on rendering
            if (step % effectiveDrawStepInterval == 0 || step == (stepsToSimulate - 1))
            {
                int drawIndex = Mathf.Min(step / effectiveDrawStepInterval, drawPoints.Length - 1);
                drawPoints[drawIndex] = virtualBody.transform.position;
            }

            // Stop if we hit the ground
            float currentAltitude_m = (virtualBody.position - orbitalPhysics.earth.transform.position).magnitude - orbitalPhysics.earth.radius_m;
            predictedMinAltitude_m = Mathf.Min(predictedMinAltitude_m, currentAltitude_m);
            predictedMaxAltitude_m = Mathf.Max(predictedMaxAltitude_m, currentAltitude_m);

            if (currentAltitude_m <= 0)
            {
                System.Array.Resize(ref drawPoints, (step / effectiveDrawStepInterval) + 1);
                hasCollided = true;
                predictedWillCollide = true;
                predictedTimeToCollision_s = (step + 1) * orbitalPhysics.timeStep;

                // Display red x png at impact point
                if (CollisionMarker != null)
                    CollisionMarker.transform.position = virtualBody.transform.position;
                break;
            }
            else
            {
                // Hide impact marker
                if (CollisionMarker != null && (orbitalPhysics == null || !orbitalPhysics.HasSatelliteCollided))
                    CollisionMarker.transform.position = new Vector3(0, 0, 0);
            }
        }

        // Draw
        if (lr == null)
            AssignLR();
        lr.positionCount = drawPoints.Length;
        lr.SetPositions(drawPoints);

        stalePath = false;
    }

    void UpdatePath()
    {
        if (orbitalPhysics == null || orbitalPhysics.satellite == null || virtualBody == null)
            return;

        // if (predictedWillCollide && predictedTimeToCollision_s > 0f)
        //     predictedTimeToCollision_s = Mathf.Max(0f, predictedTimeToCollision_s - orbitalPhysics.timeStep);

        int effectiveDrawStepInterval = Mathf.Max(1, drawStepInterval);
        // int remainingSteps = orbitalPhysics.GetRemainingSimulationSteps();
        // if (remainingSteps <= 0)
        // {
        //     drawPoints = new[] { orbitalPhysics.satellite.transform.position };
        //     if (lr == null)
        //         AssignLR();
        //     lr.positionCount = 1;
        //     lr.SetPositions(drawPoints);
        //     return;
        // }

        // int desiredDrawCount = Mathf.Max(1, Mathf.CeilToInt((float)remainingSteps / effectiveDrawStepInterval));
        // if (drawPoints == null || drawPoints.Length != desiredDrawCount)
        //     Array.Resize(ref drawPoints, desiredDrawCount);

        // if (drawPoints.Length <= 1)
        // {
        //     drawPoints[0] = orbitalPhysics.satellite.transform.position;
        //     if (lr == null)
        //         AssignLR();
        //     lr.positionCount = 1;
        //     lr.SetPositions(drawPoints);
        //     return;
        // }

        if (stepCounter++ % effectiveDrawStepInterval == 0)
        {
            Array.Copy(drawPoints, 1, drawPoints, 0, drawPoints.Length - 1);
            if (hasCollided)
                Array.Resize(ref drawPoints, Mathf.Max(1, drawPoints.Length - 1));
        }

        // if (!hasCollided)
        // {
        //     // Update velocity
        //     Vector3 acceleration = orbitalPhysics.CalculateAcceleration(virtualBody, virtualBodySimulatedTime_s);
        //     virtualBody.UpdateVelocity(orbitalPhysics.timeStep * acceleration);
        //     // Update position
        //     virtualBody.UpdatePosition(orbitalPhysics.timeStep);
        //     virtualBodySimulatedTime_s += orbitalPhysics.timeStep;

        //     // Only draw every few steps to save on rendering
        //     if (stepCounter % effectiveDrawStepInterval == 0)
        //         drawPoints[^1] = virtualBody.transform.position;
        //     else return;

        //     // Stop if we hit the ground
        //     float currentAltitude_m = (virtualBody.position - orbitalPhysics.earth.transform.position).magnitude - orbitalPhysics.earth.radius_m;
        //     if (currentAltitude_m <= 0)
        //     {
        //         hasCollided = true;

        //         // Display red x png at impact point
        //         if (CollisionMarker != null)
        //             CollisionMarker.transform.position = virtualBody.transform.position;
        //     }
        //     else
        //     {
        //         // Hide impact marker
        //         if (CollisionMarker != null && (orbitalPhysics == null || !orbitalPhysics.HasSatelliteCollided))
        //             CollisionMarker.transform.position = new Vector3(0, 0, 0);
        //     }
        // }

        // Draw
        if (lr == null)
            AssignLR();
        lr.positionCount = drawPoints.Length;
        lr.SetPositions(drawPoints);
    }

    int GetStepBudgetForPath()
    {
        int configuredSteps = Mathf.Max(1, numSteps);
        if (orbitalPhysics == null)
            return configuredSteps;

        int remainingSteps = orbitalPhysics.GetRemainingSimulationSteps();
        if (remainingSteps <= 0)
            return 1;

        return Mathf.Min(configuredSteps, remainingSteps);
    }

    void AssignLR()
    {
        lr = GetComponent<LineRenderer>();
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.widthMultiplier = 0.2f;
        lr.startColor = lr.endColor = Color.white;

        // Put orbit line in its own sorting layer
        lr.sortingLayerName = "Default";
        lr.sortingOrder = -1; // behind the satellite sprite
    }

    void ResetVirtualBody()
    {
        virtualBody.transform.position = orbitalPhysics.satellite.transform.position;
        virtualBody.orbitRadiusScaleFactor = orbitalPhysics.satellite.orbitRadiusScaleFactor;
        virtualBody.orbitRadiusShiftValue = orbitalPhysics.satellite.orbitRadiusShiftValue;
        virtualBody.position = orbitalPhysics.satellite.position;

        virtualBody.currentVelocity_mps = Application.isPlaying
            ? orbitalPhysics.satellite.currentVelocity_mps
            : orbitalPhysics.satellite.initialVelocity_mps;

        virtualBody.mass_kg = orbitalPhysics.satellite.mass_kg;
        virtualBody.surfaceArea_m2 = orbitalPhysics.satellite.surfaceArea_m2;
        virtualBodySimulatedTime_s = orbitalPhysics.SimulatedElapsedTimeSeconds;
    }

    public void RecomputePath()
    {
        ResetVirtualBody();
        CreatePath();
    }
}
