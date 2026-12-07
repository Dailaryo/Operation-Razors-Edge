//M30 level-up General feats screen: every feat, general (character-level) picks, granted feats free (FeatListScreen)
public class GeneralFeatsScreen : FeatListScreen
{
    public override LevelUpUIController.Screen ScreenId => LevelUpUIController.Screen.Feats;
    protected override bool UsesBonusPicks => false;
}