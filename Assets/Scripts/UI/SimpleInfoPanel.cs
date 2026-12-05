using UnityEngine;
using UnityEngine.InputSystem;

public class SimpleInfoPanel : MonoBehaviour
{
    public EquipmentSelector selector;
    public InputProvider input;
    GUIStyle textStyle;

   void Update()
{
    if (input == null || selector == null || selector.selected == null) return;
    SensorData s = selector.selected.GetComponent<SensorData>();
    if (s == null) return;

    int f = input.FaultRequest;
    if (f >= 0) s.SetFault(f);
}
    static string StatusColor(string st)
    {
        if (st == "Critical") return "#FF5252";
        if (st == "Warning") return "#FFC107";
        return "#4CAF50";
    }

    void OnGUI()
    {
        if (textStyle == null)
        {
            textStyle = new GUIStyle(GUI.skin.label);
            textStyle.fontSize = 20;
            textStyle.richText = true;
            textStyle.wordWrap = true;
            textStyle.normal.textColor = Color.white;
        }

        Rect panel = new Rect(20, Screen.height - 440, 500, 420);
        UITheme.DrawPanel(panel);

        EquipmentInfo e = selector != null ? selector.selected : null;
        string text;

        if (e == null)
        {
            text = "<b>ENERGY XR</b>\n\nClick equipment to inspect it.";
        }
        else
        {
            text = "<b>SELECTED EQUIPMENT</b>\n" +
                   $"ID: {e.equipmentID}\n" +
                   $"Name: {e.equipmentName}\n" +
                   $"Type: {e.equipmentType}\n" +
                   $"Status: <color={StatusColor(e.operatingStatus)}><b>{e.operatingStatus}</b></color>\n\n" +
                   e.description;

            SensorData s = e.GetComponent<SensorData>();
            if (s != null)
            {
                text += "\n\n<b>SENSOR READINGS</b>\n" +
                        $"Temperature: {s.temperature:F1} °C\n" +
                        $"Pressure: {s.pressure:F1} bar\n" +
                        $"Vibration: {s.vibration:F1} mm/s";
                if (s.hasLevel) text += $"\nLevel: {s.level:F0} %";
                text += "\n\n<i>Demo: 1 = Normal, 2 = Warning, 3 = Critical</i>";
            }
        }

        GUI.Label(new Rect(panel.x + 15, panel.y + 15, panel.width - 30, panel.height - 30), text, textStyle);
    }
}