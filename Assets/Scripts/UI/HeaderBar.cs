using UnityEngine;

public class HeaderBar : MonoBehaviour
{
    GUIStyle title, sub;

    void OnGUI()
    {
        if (title == null)
        {
            title = new GUIStyle(GUI.skin.label) { fontSize = 28, fontStyle = FontStyle.Bold };
            title.normal.textColor = Color.white;
            sub = new GUIStyle(GUI.skin.label) { fontSize = 16, alignment = TextAnchor.MiddleRight };
            sub.normal.textColor = new Color(0.7f, 0.75f, 0.8f);
        }

        UITheme.Fill(new Rect(0, 0, Screen.width, 50), new Color(0.05f, 0.07f, 0.09f, 0.95f));
        UITheme.Fill(new Rect(0, 50, Screen.width, 3), UITheme.Accent);

        GUI.Label(new Rect(20, 7, 400, 38), "ENERGY XR", title);
        GUI.Label(new Rect(Screen.width - 620, 10, 600, 30),
                  "LNG FACILITY OPERATIONS  |  SIMULATED DATA", sub);
    }
}