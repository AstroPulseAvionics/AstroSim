using UnityEngine;

public class Earth : MonoBehaviour
{
    public float radius_m = 6378000f;
    // public float earthRadiusScaleFactor = 0.00001f;
    public float earthRadiusScaleFactor = 0.0000115f;
    public float mass_kg = 5.972e24f;

    public Atmosphere atmosphere;
    public bool hasAtmosphere = true;

    void Awake()
    {
        SizeEarth();
    }

    // Called whenever values are changed in the Inspector
    void OnValidate()
    {
        SizeEarth();
    }

    void Start()
    {
        SizeEarth();
    }

    void SizeEarth()
    {
        float diameter_m = radius_m * 2f;
        float diameter_scaled = diameter_m * earthRadiusScaleFactor / 40.39f;
        transform.localScale = new Vector3(diameter_scaled, diameter_scaled, diameter_scaled);
    }

}
