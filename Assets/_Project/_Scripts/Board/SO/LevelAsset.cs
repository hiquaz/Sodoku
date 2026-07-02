using UnityEngine;

[CreateAssetMenu(menuName = "Meowdoku/Level")]
public class LevelAsset : ScriptableObject
{
    public int width;

    public int height;

    public int[] regions;
}