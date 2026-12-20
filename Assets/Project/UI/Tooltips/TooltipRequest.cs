using UnityEngine;

//A tooltip request (M33 3.1): an ID naming what to show ("stat:Defense", "feat:IronFocus") plus the object it is about
//(a Unit, a CharacterData, or null for keywords). Link tags carry only the ID; the text's owner supplies the context
public readonly struct TooltipRequest
{
    public readonly string id;
    public readonly object context;

    public TooltipRequest(string id, object context = null)
    {
        this.id = id;
        this.context = context;
    }

    //Text before the first ':' picks the provider ("stat" in "stat:Defense")
    public string Type
    {
        get
        {
            if (string.IsNullOrEmpty(id)) return "";
            int colon = id.IndexOf(':');
            return colon < 0 ? id : id.Substring(0, colon);
        }
    }

    //Text after the first ':' ("Defense" in "stat:Defense"); empty when there is none
    public string Argument
    {
        get
        {
            if (string.IsNullOrEmpty(id)) return "";
            int colon = id.IndexOf(':');
            return (colon < 0) ? "" : id.Substring(colon + 1);
        }
    }
}
