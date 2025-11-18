using UnityEngine;

[CreateAssetMenu]
public class LevelObject : ScriptableObject
{
    [TextArea(minLines: 6, maxLines: 6)]
    [SerializeField] private string levelContent;
    public string LevelContent => levelContent;
}
