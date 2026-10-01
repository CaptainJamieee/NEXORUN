using UnityEngine;

namespace Game.Configs
{
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "Configs/PlayerConfig")]
    public class PlayerConfig : ScriptableObject
    {
        public float BaseMoveSpeed;
        public float BaseJumpHeight;
    }
}
