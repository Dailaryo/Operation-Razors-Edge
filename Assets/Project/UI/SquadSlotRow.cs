using TMPro;
using UnityEngine;
using UnityEngine.UI;

//M31: one row of the New Game squad page: the slot's current character and its Replace button.
//The page clones an inactive template row once per slot
public class SquadSlotRow : MonoBehaviour
{
    public TMP_Text nameLabel;    //"Name: Species Class, level N"
    public Button replaceButton;  //opens character creation for this slot
}