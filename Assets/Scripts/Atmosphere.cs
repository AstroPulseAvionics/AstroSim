using UnityEngine;
using System.IO;
using System.Collections.Generic;
using Unity.Mathematics;

[ExecuteAlways]
public class Atmosphere : MonoBehaviour
{
    private List<string> densitiesByFiveKm = new();

    void Awake()
    {
        // Load atmosphere properties from csv file (data from https://www.ukssdc.ac.uk/wdcc1/msise90.html)
        using var reader = new StreamReader(@"Assets/Misc/atmospheric_density.csv");
        reader.ReadLine(); // Skip header line
        while (!reader.EndOfStream)
        {
            var line = reader.ReadLine();
            var values = line.Split(',');

            densitiesByFiveKm.Add(values[6]);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

float GetAtmosphericDensity(float altitude)
    {
        // Altitude ranges beyond data set
        if (altitude < 0)
            return float.Parse(densitiesByFiveKm[0]);
        if (altitude > (densitiesByFiveKm.Count - 1) * 5000)
            return 0f;

        // Round altitude down to nearest 5 km index
        int lowerIndex = Mathf.FloorToInt(altitude / 5000);
        int upperIndex = Mathf.CeilToInt(altitude / 5000);

        // Find two nearest densities
        float lowerAltitudeDensity = float.Parse(densitiesByFiveKm[lowerIndex]);
        float upperAltitudeDensity = float.Parse(densitiesByFiveKm[upperIndex]);

        // Linearly interpolate between the two densities
        float densityDifference = upperAltitudeDensity - lowerAltitudeDensity;
        float interpolatedDensity = lowerAltitudeDensity + (densityDifference * ((altitude - (lowerIndex * 5000)) / 5000));

        return interpolatedDensity;
    }

    public Vector3 CalculateDragAcceleration(Vector3 velocity, float altitude, float surfaceArea, float mass)
    {
        // Cd = 2.2 from Shivam, ask him where he got this value
        float Cd = 2.2f;
        
        // Drag equation: Fd = 0.5 * ρ * v^2 * SA * Cd
        float dragMagnitude = (float)(0.5 * GetAtmosphericDensity(altitude) * (velocity.magnitude * velocity.magnitude) * surfaceArea * Cd);

        // Always acts opposite to velocity
        Vector3 dragDirection = -math.normalize(velocity);

        Vector3 dragForce = dragDirection * dragMagnitude;
        Vector3 dragAcceleration = dragForce / mass;

        return dragAcceleration;
    }
}
