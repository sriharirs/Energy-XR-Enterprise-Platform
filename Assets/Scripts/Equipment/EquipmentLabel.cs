using UnityEngine;

public class EquipmentLabel : MonoBehaviour
{
    EquipmentInfo info;
    Renderer rend;
    GUIStyle style;

    void Start()
    {
        info = GetComponent<EquipmentInfo>();
        rend = GetComponent<Renderer>();
    }

    void OnGUI()
    {
        Camera cam = Camera.main;
        if (info == null || cam == null) return;

        Vector3 top = rend != null
            ? new Vector3(rend.bounds.center.x, rend.bounds.max.y + 0.6f, rend.bounds.center.z)
            : transform.position + Vector3.up * 2f;

        Vector3 p = cam.WorldToScreenPoint(top);
        if (p.z <= 0) return;

        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            style.normal.textColor = Color.white;
        }

        Rect r = new Rect(p.x - 45, Screen.height - p.y - 14, 90, 28);
        UITheme.Fill(r, UITheme.StatusFill(info.operatingStatus));
        GUI.Label(r, info.equipmentID, style);
    }
}