using UnityEngine;

namespace Game.Core.Abstractions
{
    public interface ISurroundingFactory
    {
        ISurrounding SpawnSurrounding(string name, Vector3 position);
    }
}