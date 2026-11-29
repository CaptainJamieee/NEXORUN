using UnityEngine;

namespace Game.Core.Abstractions
{
    public interface IVFXManager
    {
        void SpawnAfterimage(SkinnedMeshRenderer source, Vector3 position);
        void AssimilateSectionCubes(Transform area, int rows, float tweenDuration, float rowDelay);
    }
}