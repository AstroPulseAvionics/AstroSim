using UnityEngine;
using System.IO.Ports;
using Unity.VisualScripting;
using System;

[RequireComponent(typeof(OrbitalPhysics))]
public class Coms : MonoBehaviour
{
    private readonly SerialPort serial = new("/dev/cu.usbmodem113201", 9600);
    private OrbitalPhysics orbitalPhysics;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        orbitalPhysics = GetComponent<OrbitalPhysics>();

        serial.Open();
        serial.ReadTimeout = 100;
    }

    // Update is called once per frame
    void Update()
    {
        serial.Write(orbitalPhysics.currentAltitude_m.ToString());
        string data = serial.ReadLine();

        if(data.Trim() == "1") {
            orbitalPhysics.satellite.thrustEnabled = true;
        } else {
            orbitalPhysics.satellite.thrustEnabled = false;
        }
    }
}
