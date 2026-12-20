using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

//Link tooltips (M33 3.1): put on a TextMeshPro text whose links carry tooltip request IDs, as in
//<link="stat:Defense">Defense: 17</link>. While the pointer is over the text, the link under it (if any) is the
//hovered source; moving from one link to another switches the tooltip. The text's owner sets the context (the unit
//or character the links describe). The text needs Raycast Target on, or the pointer events never arrive
[RequireComponent(typeof(TMP_Text))]
public class TooltipLinkSource : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private TMP_Text text;
    private Canvas canvas;
    private object context;
    private bool pointerOver;
    private string currentLinkId;

    void Awake()
    {
        text = GetComponent<TMP_Text>();
        canvas = GetComponentInParent<Canvas>();
    }

    public void SetContext(object linkContext)
    {
        context = linkContext;
    }

    //Switches links on for a text block that screens fill at runtime: Raycast Target on, this component added if
    //it's missing, and the context its links describe
    public static void Enable(TMP_Text text, object linkContext)
    {
        if (text == null) return;

        text.raycastTarget = true;
        var links = text.GetComponent<TooltipLinkSource>();
        if (links == null) links = text.gameObject.AddComponent<TooltipLinkSource>();
        links.SetContext(linkContext);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        pointerOver = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        pointerOver = false;
        ClearLink();
    }

    //Text switched off mid-hover (panel closed) never gets its exit event
    void OnDisable()
    {
        pointerOver = false;
        ClearLink();
    }

    //Checked every frame while the pointer is over the text: the text can change under a still pointer (combat log lines)
    void Update()
    {
        if (!pointerOver) return;

        int index = TMP_TextUtilities.FindIntersectingLink(text, Input.mousePosition, EventCamera());
        string linkId = index >= 0 ? text.textInfo.linkInfo[index].GetLinkID() : null;

        if (linkId == currentLinkId) return;

        if (string.IsNullOrEmpty(linkId))
        {
            ClearLink();
            return;
        }

        currentLinkId = linkId;

        if (TooltipService.Instance != null)
            TooltipService.Instance.BeginHover(this, new TooltipRequest(linkId, context));
    }

    void ClearLink()
    {
        if (currentLinkId == null) return;

        currentLinkId = null;

        if (TooltipService.Instance != null)
            TooltipService.Instance.EndHover(this);
    }

    //Screen Space Overlay canvases (UIRoot and its nested canvases) need no camera; world-space text (unit labels) does
    Camera EventCamera()
    {
        if (canvas == null) return null;

        Canvas root = canvas.rootCanvas;
        if (root.renderMode == RenderMode.ScreenSpaceOverlay) return null;

        return root.worldCamera != null ? root.worldCamera : Camera.main;
    }
}
