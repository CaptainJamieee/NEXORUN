using UnityEngine;

namespace Game.Editor
{   
    [CreateAssetMenu(fileName = "EditorConfig", menuName = "Configs/EditorConfig")]
    public class EditorConfig : ScriptableObject
    {
        public GamePlatform platform;
    }

    public enum GamePlatform
    {
        Mobile,
        Desktop
    }
}