using UnityEngine;

//A glossary term's display data (M33 3.4). Rules text is written in step 19
public class KeywordDefinition
{
    public string keywordId;
    public string displayName;
    public string rulesText;
    public string flavorText; //Optional flavor, shown under the rules text in a different style

    public KeywordDefinition(string keywordId, string displayName, string rulesText = null)
    {
        this.keywordId = keywordId;
        this.displayName = displayName;
        this.rulesText = rulesText;
    }
}