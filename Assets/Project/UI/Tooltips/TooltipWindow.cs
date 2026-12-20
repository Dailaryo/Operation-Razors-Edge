using TMPro;
using UnityEngine;
using UnityEngine.UI;

//One tooltip window. The service clones the scene template, one copy per chain level (pinned chains are step 4)
public class TooltipWindow : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private TooltipLinkSource bodyLinks; //Links in the body open the next tooltip once this one is pinned
    [SerializeField] private Image background;
    [SerializeField] private Color pinnedColor = new Color(0.137f, 0.176f, 0.255f, 0.94f);

    private Color normalColor;
    private bool colorCached;

    public RectTransform Rect => (RectTransform)transform;
    public bool IsOpen => gameObject.activeSelf;

    //context: the opening request's context, passed on to links in the body (a keyword about this unit stays about it)
    public void Show(TooltipContent content, object context)
    {
        titleText.text = content.title ?? "";
        titleText.gameObject.SetActive(!string.IsNullOrEmpty(content.title));
        bodyText.text = content.body ?? "";

        if (bodyLinks != null)
            bodyLinks.SetContext(context);

        gameObject.SetActive(true);
        SetPinned(false);

        //Size to the new text now, so placement uses this frame's size
        LayoutRebuilder.ForceRebuildLayoutImmediate(Rect);
    }

    public void Hide() => gameObject.SetActive(false);

    public void SetPinned(bool pinned)
    {
        if (background == null) return;

        if (!colorCached)
        {
            normalColor = background.color;
            colorCached = true;
        }

        background.color = pinned ? pinnedColor : normalColor;
    }

    public bool ContainsScreenPoint(Vector2 screenPoint) =>
        IsOpen && RectTransformUtility.RectangleContainsScreenPoint(Rect, screenPoint, null);
}
