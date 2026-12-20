using UnityEngine;
using UnityEngine.EventSystems;

//Tooltip trigger (M33 3.1): put on any UI element with a raycast-target graphic (button, icon, portrait). Hovering it
//asks the tooltip service for its request. Fixed tooltips (keywords) set Request Id in the Inspector; screens that
//build elements at runtime call SetRequest with the ID and the unit or character it describes.
//Pointer events still reach a Button that isn't interactable, so a greyed-out action can explain why
public class TooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private string requestId;
    private object context;

    public void SetRequest(string id, object requestContext = null)
    {
        requestId = id;
        context = requestContext;
    }

    //Adds a trigger to an element built at runtime (or reuses its trigger) and sets the request
    public static void Attach(Component element, string id, object requestContext = null)
    {
        if (element == null) return;

        var trigger = element.GetComponent<TooltipTrigger>();
        if (trigger == null) trigger = element.gameObject.AddComponent<TooltipTrigger>();
        trigger.SetRequest(id, requestContext);
    }

    public void ClearRequest() => SetRequest(null);

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (string.IsNullOrEmpty(requestId) || TooltipService.Instance == null) return;

        TooltipService.Instance.BeginHover(this, new TooltipRequest(requestId, context));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (TooltipService.Instance != null)
            TooltipService.Instance.EndHover(this);
    }

    //A trigger switched off mid-hover (panel closed, button destroyed on an action bar rebuild) never gets its exit event
    void OnDisable()
    {
        if (TooltipService.Instance != null)
            TooltipService.Instance.EndHover(this);
    }
}
