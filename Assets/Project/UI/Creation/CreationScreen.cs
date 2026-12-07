using UnityEngine;

//M31: base for each creation screen panel (Identity, Genotype, Background). A screen is a child of the creation panel;
//the session finds it with GetComponentsInChildren, so it only has to exist under the panel and name its Screen
public abstract class CreationScreen : MonoBehaviour
{
    public abstract CharacterCreationUIController.Screen ScreenId { get; }

    //M31: how wide the creation panel's screen area is while this screen shows; the description pane takes the rest.
    //Short lists (Species) use less so long descriptions get room
    [SerializeField] private float screenAreaWidth = 560f;
    public float ScreenAreaWidth => screenAreaWidth;

    //Fills the panel from session.Draft. Called every time the screen is shown
    public abstract void Show(CharacterCreationUIController session);

    //False holds the player on this screen; reason is shown on the problems line. Default: no requirement
    public virtual bool CanContinue(CharacterCreationUIController session, out string reason)
    {
        reason = null;
        return true;
    }
}