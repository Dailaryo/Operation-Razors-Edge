using UnityEngine;
using System;
using System.Collections.Generic;

//D12: id -> portrait sprite, mirroring AudioMapping. Lookups use CharacterData.portraitId (a pregen's defaults to its
//characterId, a PregenIds value). M31: customPortraits are the set offered on the creation Identity screen
[CreateAssetMenu(fileName = "PortraitMapping", menuName = "UI/PortraitMapping")]
public class PortraitMapping : ScriptableObject
{
    public List<PortraitEntry> portraits = new List<PortraitEntry>();

    //M31: portraits a custom character can pick, in picker order. Kept apart from the pregen faces so those aren't offered
    public List<PortraitEntry> customPortraits = new List<PortraitEntry>();

    //Shown for any unmapped id
    public Sprite fallbackAlly;

    [Serializable]
    public class PortraitEntry
    {
        public string id;      //portraitId value, e.g. "harvey_jones" or "custom_portrait_01"
        public Sprite sprite;
    }

    //Mapped sprite for this id from either list, or the fallback when the id is missing, unmapped or has no sprite
    public Sprite GetPortrait(string id)
    {
        if (!string.IsNullOrEmpty(id))
        {
            PortraitEntry entry = portraits.Find(e => e.id == id) ?? customPortraits.Find(e => e.id == id);
            if (entry != null && entry.sprite != null) return entry.sprite;
        }

        return fallbackAlly;
    }

    //M31: the Identity screen's default pick, the first usable custom portrait ("" when none are set up)
    public string FirstCustomPortraitId
    {
        get
        {
            PortraitEntry entry = customPortraits.Find(e => e != null && e.sprite != null && !string.IsNullOrEmpty(e.id));
            return entry != null ? entry.id : "";
        }
    }
}