using UnityEngine;

namespace Game.Configs
{
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "Configs/PlayerConfig")]
    public class PlayerConfig : ScriptableObject
    {
        public float baseMoveSpeed;
        public float baseJumpHeight;
    }
}
