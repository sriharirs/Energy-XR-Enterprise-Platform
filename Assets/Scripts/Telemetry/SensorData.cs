using UnityEngine;

public class SensorData : MonoBehaviour
{
    [Header("Base values (illustrative demo numbers)")]
    public float baseTemperature = 68f;   // °C
    public float basePressure = 12.5f;    // bar
    public float baseVibration = 3.2f;    // mm/s
    public float baseLevel = 76f;         // %
    public bool hasLevel = false;

    [Header("Current readings")]
    public float temperature;
    public float pressure;
    public float vibration;
    public float level;

    [Header("Demo thresholds (not real plant limits)")]
    public float warnTemperature = 75f,  critTemperature = 85f;
    public float warnPressure = 14f,     critPressure = 16f;
    public float warnVibration = 4.5f,   critVibration = 6f;

    [Header("Status")]
    public string status = "Operational";
    public int fault = 0;                 // 0 normal, 1 warning, 2 critical
    public float updateInterval = 1f;

    float timer, seed;
    EquipmentInfo info;
    Renderer rend;
    Color originalColor;

    void Start()
    {
        seed = Random.value * 100f;
        info = GetComponent<EquipmentInfo>();
        rend = GetComponent<Renderer>();
        if (rend != null) originalColor = rend.material.color;
        Simulate();
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= updateInterval)
        {
            timer = 0f;
            Simulate();
        }
    }

    public void SetFault(int level)
    {
        fault = level;
        Simulate();
    }

    void Simulate()
    {
        float t = Time.time * 0.3f + seed;
        temperature = baseTemperature + (Mathf.PerlinNoise(t, 0.1f) - 0.5f) * 4f;
        pressure    = basePressure    + (Mathf.PerlinNoise(t, 0.5f) - 0.5f) * 1.0f;
        vibration   = baseVibration   + (Mathf.PerlinNoise(t, 0.9f) - 0.5f) * 0.8f;
        level       = baseLevel       + (Mathf.PerlinNoise(t, 1.3f) - 0.5f) * 2f;

        if (fault == 1) { temperature += 10f; vibration += 2f; }
        if (fault == 2) { temperature += 20f; vibration += 4f; pressure += 3f; }

        Evaluate();
    }

    void Evaluate()
    {
        if (temperature >= critTemperature || pressure >= critPressure || vibration >= critVibration)
            status = "Critical";
        else if (temperature >= warnTemperature || pressure >= warnPressure || vibration >= warnVibration)
            status = "Warning";
        else
            status = "Operational";

        if (info != null) info.operatingStatus = status;

        if (rend != null)
        {
            if (status == "Critical") rend.material.color = new Color(0.9f, 0.2f, 0.2f);
            else if (status == "Warning") rend.material.color = new Color(0.95f, 0.75f, 0.1f);
            else rend.material.color = originalColor;
        }
    }
}