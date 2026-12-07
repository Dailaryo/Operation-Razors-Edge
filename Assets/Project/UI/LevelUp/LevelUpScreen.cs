using UnityEngine;

//M30: base for each level-up screen panel. A screen is a child of Panel_LevelUp; the session finds it with
//GetComponentsInChildren, so it only has to exist under the panel and name its Screen
public abstract class LevelUpScreen : MonoBehaviour
{
    public abstract LevelUpUIController.Screen ScreenId { get; }

    //Fills the panel from the session.Draft, session.Preview and session.LeveledBase.  Called every time the screen is shown
    public abstract void Show(LevelUpUIController session);

    //False holds the player on this screen; reason is shown on the problems line. Default: no requirement
    public virtual bool CanContinue(LevelUpUIController session, out string reason)
    {
        reason = null;
        return true;
    }
}
