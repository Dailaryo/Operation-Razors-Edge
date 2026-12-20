using UnityEngine;

//What a tooltip shows.  Built when the tooltip opens, never precomputed.  Per-type layouts come in step 11
public class TooltipContent
{
    public string title;
    public string body;

    public TooltipContent(string title, string body)
    {
        this.title = title;
        this.body = body;
    }
}
