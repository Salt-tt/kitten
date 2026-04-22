using UnityEngine;

[System.Serializable]
public class ActionConfig
{
    public InteractionType type;
    [TextArea] public string tipText;
    public string animBoolName;
    public float needHoldTime = 3f;
}