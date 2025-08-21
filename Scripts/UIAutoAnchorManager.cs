using UnityEngine;
using UnityEngine.UI;
using TMPro; // If you are using TextMeshPro

public class UIAutoAnchorManager : MonoBehaviour
{
    [Header("UI Categories to Apply")]
    public bool applyToButtons = true;
    public bool applyToImages = true;
    public bool applyToTexts = true;
    public bool applyToTextMeshPro = true;

    [ContextMenu("Fix Anchors in Children")]
    public void FixAnchorsInChildren()
    {
        RectTransform[] allChildren = GetComponentsInChildren<RectTransform>(true);

        foreach (RectTransform rt in allChildren)
        {
            if (rt == transform) continue; // Skip the root object itself

            bool shouldApply = false;

            // Check component types
            if (applyToButtons && rt.GetComponent<Button>() != null) shouldApply = true;
            if (applyToImages && rt.GetComponent<Image>() != null) shouldApply = true;
            if (applyToTexts && rt.GetComponent<Text>() != null) shouldApply = true;
            if (applyToTextMeshPro && rt.GetComponent<TextMeshProUGUI>() != null) shouldApply = true;

            if (shouldApply)
            {
                ApplyAnchorFix(rt);
            }
        }

        Debug.Log("Anchors fixed for selected UI elements.");
    }

    void ApplyAnchorFix(RectTransform rt)
    {
        RectTransform parent = rt.parent as RectTransform;
        if (parent == null) return;

        Vector2 newAnchorMin = new Vector2(
            rt.anchorMin.x + rt.offsetMin.x / parent.rect.width,
            rt.anchorMin.y + rt.offsetMin.y / parent.rect.height
        );

        Vector2 newAnchorMax = new Vector2(
            rt.anchorMax.x + rt.offsetMax.x / parent.rect.width,
            rt.anchorMax.y + rt.offsetMax.y / parent.rect.height
        );

        rt.anchorMin = newAnchorMin;
        rt.anchorMax = newAnchorMax;

        // Reset offsets so the element is locked to new anchors
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

   
}
