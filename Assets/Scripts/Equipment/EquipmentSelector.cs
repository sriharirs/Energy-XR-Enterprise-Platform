using UnityEngine;

public class EquipmentSelector : MonoBehaviour
{
    public InputProvider input;
    public EquipmentInfo selected;

    void Update()
    {
        if (input == null || !input.SelectPressed) return;

        if (Physics.Raycast(input.PointerRay, out RaycastHit hit, 200f))
        {
            EquipmentInfo info = hit.collider.GetComponentInParent<EquipmentInfo>();
            if (info != null)
            {
                selected = info;
                Debug.Log($"Selected {info.equipmentID} - {info.equipmentName}");
            }
        }
    }
}