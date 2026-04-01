
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DialogLine
{
    public string npcName;
    public string dialogText;
}

[CreateAssetMenu(fileName = "NewDialog", menuName = "SecondTide/Dialog")]
public class DialogAsset : ScriptableObject
{
    public List<DialogLine> dialogLines = new List<DialogLine>();
}