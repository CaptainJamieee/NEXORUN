using UnityEngine;

namespace Game.Core.Abstractions
{
    public interface ISectionFactory
    {
        ISection SpawnSection(string name, Vector3 position);
    }
}