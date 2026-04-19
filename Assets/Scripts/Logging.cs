using UnityEngine;
using System.IO;
using System.Text;
using Sirenix.OdinInspector;

[RequireComponent(typeof(OrbitalPhysics))]
public class Logging : MonoBehaviour
{
    private OrbitalPhysics orbitalPhysics;
    private StreamWriter contWriter;
    public string filePathStart = "Assets/Misc/raw_data_";
    public string filePathEnd = ".csv";
    private string filePath;
    public bool logging = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        orbitalPhysics = GetComponent<OrbitalPhysics>();

        int fileIndex = 0;
        while (File.Exists($"{filePathStart}{fileIndex}{filePathEnd}"))
            fileIndex++;

        filePath = $"{filePathStart}{fileIndex}{filePathEnd}";

        using (StreamWriter writer = new(filePath, false, Encoding.UTF8))
        {
            // Write the header line
            writer.WriteLine("Simulation Time (s), Altitude (m), Speed (m/s), Thrust (N), Drag (N)");
        }

        contWriter = new(filePath, true, Encoding.UTF8);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (!logging || contWriter == null || orbitalPhysics == null || orbitalPhysics.satellite == null)
        {
            return;
        }

        contWriter.WriteLine($"{Time.time}, {orbitalPhysics.currentAltitude_m}, {orbitalPhysics.satellite.currentVelocity_mps.magnitude}, {orbitalPhysics.satellite.currentThrust_N}, {orbitalPhysics.currentDragAcceleration.magnitude * orbitalPhysics.satellite.mass_kg}");
    }

    void OnDestroy()
    {
        if (contWriter != null)
        {
            contWriter.Close();
        }
    }
}
