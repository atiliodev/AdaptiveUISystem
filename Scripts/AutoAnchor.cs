using UnityEngine;

public class AutoAnchor : MonoBehaviour
{
    [ContextMenu("Fix Anchors")]
    void FixAnchors()
    {
        RectTransform rt = GetComponent<RectTransform>();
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
