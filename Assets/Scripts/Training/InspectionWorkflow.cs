using UnityEngine;
using UnityEngine.InputSystem;

public class InspectionWorkflow : MonoBehaviour
{
    public EquipmentSelector selector;
    public InputProvider input;
    public string scenarioName = "LNG Facility - Routine Equipment Inspection";
    public string targetEquipmentID = "P-101";

    public string[] tasks =
    {
        "Locate equipment P-101.\nClick the Transfer Pump to continue.",
        "Review the equipment information panel.\nPress SPACE to continue.",
        "Inspect the simulated sensor readings.\nPress SPACE to continue.",
        "Identify the equipment status.\nPress 2 to simulate a fault and wait for the Warning status.",
        "Complete the inspection.\nPress SPACE to submit."
    };

    public int currentStep = 0;

    public bool IsComplete => currentStep >= tasks.Length;
    public int TotalCheckpoints => tasks.Length;
    public int CompletedCount => Mathf.Min(currentStep, tasks.Length);
    public string Result => IsComplete ? "PASS" : "IN PROGRESS";

    void Update()
{
    if (input == null) return;

    if (IsComplete)
    {
        if (input.RestartPressed) Restart();
        return;
    }

    bool space = input.ConfirmPressed;
        EquipmentInfo sel = selector != null ? selector.selected : null;
        bool targetSelected = sel != null && sel.equipmentID == targetEquipmentID;

        switch (currentStep)
        {
            case 0: if (targetSelected) currentStep++; break;
            case 1:
            case 2: if (targetSelected && space) currentStep++; break;
            case 3: if (targetSelected && sel.operatingStatus == "Warning") currentStep++; break;
            case 4: if (space) currentStep++; break;
        }
    }

    public void Restart()
    {
        currentStep = 0;
        foreach (SensorData s in FindObjectsByType<SensorData>(FindObjectsSortMode.None))
            s.SetFault(0);
        if (selector != null) selector.selected = null;
    }
}