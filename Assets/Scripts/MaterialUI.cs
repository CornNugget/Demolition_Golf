using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MaterialUI : MonoBehaviour
{
    [SerializeField] private BallMaterialController ballController;

    // Same order as BallMaterialType: Regular, Stone, Diamond
    [SerializeField] private Image[] slotBackgrounds;
    [SerializeField] private Image[] keyBackgrounds;
    [SerializeField] private GameObject[] lockIcons;
    [SerializeField] private TMP_Text[] labels;

    [SerializeField] private Color selectedColor = new Color(1f, 0.8f, 0.2f);
    [SerializeField] private Color unlockedColor = Color.white;
    [SerializeField] private Color lockedColor = new Color(0.4f, 0.4f, 0.4f);

    [SerializeField] private Color selectedOutlineColor = new Color32(169, 239, 63, 255);
    [SerializeField] private Color unlockedOutlineColor = new Color32(78, 139, 100, 255);
    [SerializeField] private Color lockedOutlineColor = new Color32(45, 112, 116, 255);

    void Update()
    {
        RefreshUI();
    }

    void RefreshUI()
    {
        if (ballController == null) return;

        for (int i = 0; i < slotBackgrounds.Length; i++)
        {
            BallMaterialType type = (BallMaterialType)i;
            bool unlocked = ballController.IsMaterialUnlocked(type);
            bool selected = ballController.currentMaterial == type;

            if (lockIcons[i] != null)
                lockIcons[i].SetActive(!unlocked);

            if (selected)
                slotBackgrounds[i].color = selectedColor;
            else if (unlocked)
                slotBackgrounds[i].color = unlockedColor;
            else
                slotBackgrounds[i].color = lockedColor;

            Outline outline = slotBackgrounds[i].GetComponent<Outline>();

            Color outlineColor;

            if (selected)
                outlineColor = selectedOutlineColor;
            else if (unlocked)
                outlineColor = unlockedOutlineColor;
            else
                outlineColor = lockedOutlineColor;

            if (outline)
                outline.effectColor = outlineColor;

            if (keyBackgrounds != null && i < keyBackgrounds.Length && keyBackgrounds[i] != null)
                keyBackgrounds[i].color = outlineColor;

            if (unlocked && labels != null && i < labels.Length && labels[i] != null)
                labels[i].text = type.ToString();
        }
    }
}
