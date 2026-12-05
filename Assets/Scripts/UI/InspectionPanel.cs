using UnityEngine;

public class InspectionPanel : MonoBehaviour
{
    public InspectionWorkflow workflow;
    GUIStyle textStyle;

    void OnGUI()
    {
        if (workflow == null) return;

        if (textStyle == null)
        {
            textStyle = new GUIStyle(GUI.skin.label);
            textStyle.fontSize = 20;
            textStyle.richText = true;
            textStyle.wordWrap = true;
            textStyle.normal.textColor = Color.white;
        }

        Rect panel = new Rect(Screen.width - 540, 70, 520, 280);
        UITheme.DrawPanel(panel);
        

        string text;
        if (!workflow.IsComplete)
        {
            text = $"<b>{workflow.scenarioName}</b>\n\n" +
                   $"<b>INSPECTION TASK {workflow.currentStep + 1:00}</b>\n\n" +
                   workflow.tasks[workflow.currentStep] + "\n\n" +
                   $"Progress: {workflow.CompletedCount}/{workflow.TotalCheckpoints}";
        }
        else
        {
            text = "<b>INSPECTION COMPLETED</b>\n\n" +
                   $"Scenario: {workflow.scenarioName}\n" +
                   $"Equipment inspected: {workflow.targetEquipmentID}\n" +
                   $"Tasks completed: {workflow.CompletedCount}/{workflow.TotalCheckpoints}\n" +
                   $"Result: <color=#4CAF50><b>{workflow.Result}</b></color>\n\n" +
                   "Training session completed.\n<i>Press R to restart.</i>";
        }

        GUI.Label(new Rect(panel.x + 15, panel.y + 15, panel.width - 30, panel.height - 30), text, textStyle);
    }
}