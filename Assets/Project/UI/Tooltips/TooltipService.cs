using System.Collections.Generic;
using UnityEngine;

//Tooltip service (M33 3.1): one shared tooltip layer above every screen. Sources report hover start and end; after a
//short delay the service builds the content from the request's provider and places a window beside the pointer.
//Right-click pins the newest tooltip so the pointer can move onto it; links inside a pinned tooltip open the next one
//in the chain, which can be pinned in turn. An unpinned tooltip closes once the pointer is over neither its source
//nor its window; a chain of pinned tooltips closes once the pointer is off every window in it.
//Right-click never closes anything
public class TooltipService : MonoBehaviour
{
    public static TooltipService Instance;

    [SerializeField] private TooltipWindow windowTemplate;
    [SerializeField] private float hoverDelay = 0.4f; //Seconds the pointer rests on a source before its tooltip opens
    [SerializeField] private float closeGrace = 0.1f; //Seconds allowed to cross from a source onto its tooltip
    [SerializeField] private Vector2 pointerOffset = new Vector2(16f, -16f); //Canvas units from the pointer to the window's corner

    //One open tooltip in the chain. Level 0 comes from a source on a screen; each later level from a link in the
    //pinned window before it
    private class Level
    {
        public TooltipRequest request;
        public Component source;
        public bool sourceHovered;
        public bool pinned;
    }

    private RectTransform layer;
    private readonly List<TooltipWindow> windows = new List<TooltipWindow>(); //windows[i] shows chain[i]
    private readonly List<Level> chain = new List<Level>();
    private readonly Dictionary<string, System.Func<TooltipRequest, TooltipContent>> providers =
        new Dictionary<string, System.Func<TooltipRequest, TooltipContent>>();

    //A hovered source waiting out the delay
    private bool hasPending;
    private Component pendingSource;
    private TooltipRequest pendingRequest;
    private int pendingLevel;
    private bool pendingHovered;
    private float pendingTime;

    private float topOutsideTime; //Pointer off an unpinned newest tooltip and its source
    private float chainOutsideTime; //Pointer off every window of an all-pinned chain

    //TileHighlighter skips its right-click Cancel while this is true, so that right-click only pins
    public bool IsShowing => chain.Count > 0;

    void Awake()
    {
        Instance = this;
        RegisterProvider("rules", RulesText.Provide); //M33: rules text value links (step 9)
        RegisterProvider("def", DefinitionLinks.Provide); //M33: description tooltips for any ID (step 10)
        RegisterProvider("stat", StatTooltips.Provide); //M33: a character's numbers (step 12)
        RegisterProvider("effect", StatusEffectTooltips.Provide); //M33: status effect chips on units (step 13)
        RegisterProvider("roll", request => int.TryParse(request.Argument, out int id) && CombatLog.TryGetRoll(id, out var roll)
            ? TooltipLayouts.Breakdown(roll) : null); //M33: combat log roll records (step 14)
        RegisterProvider("item", ItemTooltips.Provide); //M33: items and comparisons (step 16)
        RegisterProvider("breakdown", request => request.context is StatBreakdown breakdown
            ? TooltipLayouts.Breakdown(breakdown) : null); //M33: a breakdown the screen already built (step 17)
        layer = (RectTransform)transform;

        if (windowTemplate != null)
            windowTemplate.gameObject.SetActive(false);
    }

    //Each tooltip type registers once ( breakdowns, descriptions, keywords...). A second registration replaces the first
    public void RegisterProvider(string type, System.Func<TooltipRequest, TooltipContent> provider)
    {
        providers[type] = provider;
    }

    //Pointer entered a source (a trigger component, a link in a text). Starts the delay; a tooltip open for anything else closes
    public void BeginHover(Component source, TooltipRequest request)
    {
        if (source == null) return;

        int level = LevelFor(source);

        //Links in an unpinned tooltip don't open more tooltips: it has to be pinned first
        if (level > 0 && !chain[level - 1].pinned) return;

        //Back onto the source of the tooltip already open at this level
        if (level < chain.Count && chain[level].source == source && chain[level].request.id == request.id)
        {
            chain[level].sourceHovered = true;
            return;
        }

        //Back onto the source already waitin out the delay
        if (hasPending && pendingSource == source && pendingRequest.id == request.id)
        {
            pendingHovered = true;
            return;
        }

        //Anything else replaces this level and every level after it
        CloseFrom(level);

        hasPending = true;
        pendingSource = source;
        pendingRequest = request;
        pendingLevel = level;
        pendingHovered = true;
        pendingTime = 0f;
    }

    //Pointer left a source.  A pending tooltip is cancelled; an open one stays while the pointer is on it
    public void EndHover(Component source)
    {
        if (hasPending && pendingSource == source)
            pendingHovered = false;

        foreach (var level in chain)
            if (level.source == source)
                level.sourceHovered = false;
    }

    public void CloseAll()
    {
        CloseFrom(0);
        hasPending = false;
    }

    void Update()
    {
        DropDeadSources();

        //Right-click pins the newest tooltip; it never closes one
        if (Input.GetMouseButtonDown(1))
            PinTop();

        UpdatePending();
        UpdateClosing();
    }

    //A source destroyed or switched off (panel closed, action bar rebuilt) never reports leaving
    void DropDeadSources()
    {
        if (hasPending && !IsLive(pendingSource))
            hasPending = false;

        for (int i = 0; i < chain.Count; i++)
        {
            if (!IsLive(chain[i].source))
            {
                CloseFrom(i);
                break;
            }
        }
    }

    static bool IsLive(Component source) => source != null && source.gameObject.activeInHierarchy;

    void PinTop()
    {
        if (chain.Count == 0) return;

        int top = chain.Count - 1;
        if (chain[top].pinned) return;

        chain[top].pinned = true;
        windows[top].SetPinned(true);
        chainOutsideTime = 0f;
    }

    void UpdatePending()
    {
        if (!hasPending) return;

        //Left before the delay ran out
        if (!pendingHovered)
        {
            hasPending = false;
            return;
        }

        pendingTime += Time.unscaledDeltaTime;
        if (pendingTime < hoverDelay) return;

        hasPending = false;
        Open(pendingLevel, pendingSource, pendingRequest);
    }

    void UpdateClosing()
    {
        if (chain.Count == 0) return;

        Vector2 pointer = Input.mousePosition;
        int top = chain.Count - 1;

        //Unpinned newest tooltip: closes once the pointer is off both its source and its window.
        //The pinned tooltips below it stay; they are checked once it has closed
        if (!chain[top].pinned)
        {
            if (chain[top].sourceHovered || windows[top].ContainsScreenPoint(pointer))
            {
                topOutsideTime = 0f;
                return;
            }

            topOutsideTime += Time.unscaledDeltaTime;
            if (topOutsideTime >= closeGrace)
                CloseFrom(top);
            return;
        }

        //Every open tooltip is pinned: the chain stays while the pointer is on any of its windows or the first one's source
        if (chain[0].sourceHovered || PointerOnAnyWindow(pointer))
        {
            chainOutsideTime = 0f;
            return;
        }

        chainOutsideTime += Time.unscaledDeltaTime;
        if (chainOutsideTime >= closeGrace)
            CloseAll();
    }

    bool PointerOnAnyWindow(Vector2 pointer)
    {
        for (int i = 0; i < chain.Count; i++)
            if (windows[i].ContainsScreenPoint(pointer))
                return true;

        return false;
    }

    //The level a source opens: one past the window it sits in, or 0 for a source on a screen
    int LevelFor(Component source)
    {
        for (int i = 0; i < chain.Count; ++i)
            if (source.transform.IsChildOf(windows[i].transform))
                return i + 1;

        return 0;
    }

    void Open(int level, Component source, TooltipRequest request)
    {
        CloseFrom(level);
        if (chain.Count != level) return; //The window this level hangs from closed while the delay ran

        var window = GetWindow(level);
        chain.Add(new Level { request = request, source = source, sourceHovered = true, pinned = false });

        window.Show(BuildContent(request), request.context);
        Place(window, Input.mousePosition);
        topOutsideTime = 0f;
    }

    //Closes this level and every level after it, newest first
    void CloseFrom(int level)
    {
        for (int i = chain.Count - 1; i >= level; i--)
        {
            windows[i].Hide();
            chain.RemoveAt(i);
        }

        //A pending tooltip whose parent window just closed has nowhere to open
        if (hasPending && pendingLevel > chain.Count)
            hasPending = false;
    }

    TooltipContent BuildContent(TooltipRequest request)
    {
        if (providers.TryGetValue(request.Type, out var provider))
        {
            var content = provider(request);
            if (content != null) return content;
        }

        Debug.LogWarning($"[Tooltip] No content for '{request.id}' (provider '{request.Type}' missing or returned nothing)");
        return new TooltipContent(request.id, "Tooltip pending");
    }

    //The window's top-left corner goes at the pointer plus the offset. If that runs off the right or bottom edge it
    //flips to the pointer's other side, then it is clamped so it always stays on screen
    void Place(TooltipWindow window, Vector2 screenPoint)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(layer, screenPoint, null, out Vector2 pointer);
        Rect bounds = layer.rect;
        Vector2 size = window.Rect.rect.size;

        float x = pointer.x + pointerOffset.x;
        if (x + size.x > bounds.xMax)
            x = pointer.x - pointerOffset.x - size.x;

        float y = pointer.y + pointerOffset.y; //Top edge
        if (y - size.y < bounds.yMin)
            y = pointer.y - pointerOffset.y + size.y;

        x = Mathf.Clamp(x, bounds.xMin, Mathf.Max(bounds.xMin, bounds.xMax - size.x));
        y = Mathf.Clamp(y, Mathf.Min(bounds.yMax, bounds.yMin + size.y), bounds.yMax);

        window.Rect.localPosition = new Vector3(x, y, 0f);
    }

    //Window for a chain level, cloned from the template the first time that level is needed.
    //Later levels are later siblings, so they draw above the earlier ones
    TooltipWindow GetWindow(int level)
    {
        while (windows.Count <= level)
        {
            var copy = Instantiate(windowTemplate, layer);
            copy.name = $"TooltipWindow_{windows.Count}";
            copy.gameObject.SetActive(false);
            windows.Add(copy);
        }

        return windows[level];
    }
}
