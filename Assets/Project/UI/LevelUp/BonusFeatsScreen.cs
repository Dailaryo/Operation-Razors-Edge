//M30 level-up Class bonus feats screen: only the class bonus list for the character's path, class bonus picks
//(FeatListScreen). Shown on levels that grant a class bonus pick, including when the pick will be lost
public class BonusFeatsScreen : FeatListScreen
{
    public override LevelUpUIController.Screen ScreenId => LevelUpUIController.Screen.BonusFeats;
    protected override bool UsesBonusPicks => true;
}