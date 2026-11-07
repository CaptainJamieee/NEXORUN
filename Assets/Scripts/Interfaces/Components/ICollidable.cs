using Game.Enums;

namespace Game.Core.Abstractions
{
    public interface ICollidable
    {   
        CollisionResponse GetResponse(CollisionType type);
        CollisionType GetForcedColType(out CollisionType type);
    }
}