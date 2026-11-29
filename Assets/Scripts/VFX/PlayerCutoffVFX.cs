using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Game
{
    public class PlayerCutoffVFX : MonoBehaviour
    {   
        [SerializeField] private List<SkinnedMeshRenderer> _renderers;
        private const string CutoffHeight = "_CutoffHeight";

        private void Awake()
        {
            ChangeCutoff(1.1f);
        }

        public void Dissimilate(float duration = 1, float delay = 0f)
        {
            TweenCutoff(-1.15f, duration, delay);
        }

        private void TweenCutoff(float endValue, float duration, float delay = 0f)
        {
            foreach (var r in _renderers)
            {
                var mat = r.sharedMaterial;

                mat.DOFloat(endValue, CutoffHeight, duration).SetDelay(delay);
            }
        }

        private void ChangeCutoff(float value)
        {
            foreach (var r in _renderers)
            {
                var mat = r.sharedMaterial;
                mat.SetFloat(CutoffHeight, value);
            }
        }
    }
}
