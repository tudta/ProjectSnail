using UnityEngine;

[CreateAssetMenu(
    fileName = "NewLevel",
    menuName = "Idle RPG/Level Definition"
)]
public class LevelDefinition : ScriptableObject
{
    [Header("Level Information")]
    [SerializeField] private int levelNumber = 1;
    [SerializeField] private string levelName = "Forgotten Path";

    [TextArea]
    [SerializeField] private string description;

    public int LevelNumber => levelNumber;
    public string LevelName => levelName;
    public string Description => description;
}