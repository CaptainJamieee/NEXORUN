using System;
using DG.Tweening;
using UnityEngine;

namespace Game
{   
    [RequireComponent(typeof(MeshRenderer))]
    [RequireComponent(typeof(MeshFilter))]
    public class Afterimage : MonoBehaviour
    {   
        public Vector3 Position {get => _transform.position; set => _transform.position = value;}

        public event Action OnFadedOut;

        private MeshRenderer _renderer;
        private MeshFilter _meshFilter;

        private static readonly int BaseColorID = Shader.PropertyToID("_BaseColor");
        private static readonly int ShadeColorID = Shader.PropertyToID("_ShadeColor");
        private static readonly int OutlineColorID = Shader.PropertyToID("_OutlineColor");
        private static readonly int ShadeThresholdID = Shader.PropertyToID("_Threshold");
        private static readonly int OutlineThicknessID = Shader.PropertyToID("_OutlineThickness");
        private static readonly int AlphaID = Shader.PropertyToID("_Alpha");

        private Mesh _bakedMesh;
        private MaterialPropertyBlock _properties;
        private Transform _transform;

        private void Awake()
        {
            _renderer = GetComponent<MeshRenderer>();
            _meshFilter = GetComponent<MeshFilter>();
            _transform = transform;

            _properties = new();
            _bakedMesh = new();
            _meshFilter.sharedMesh = _bakedMesh;
            gameObject.SetActive(false);
        }

        public void Spawn(SkinnedMeshRenderer source)
        {
            gameObject.SetActive(true);

            source.BakeMesh(_bakedMesh);

            transform.SetPositionAndRotation(
                source.transform.position,
                source.transform.rotation
            );

            transform.localScale = source.transform.lossyScale;

            var baseColor = source.sharedMaterial.GetColor(BaseColorID);
            var shadeColor = source.sharedMaterial.GetColor(ShadeColorID);
            var outlineColor = source.sharedMaterial.GetColor(OutlineColorID);
            var shadeThreshold = source.sharedMaterial.GetFloat(ShadeThresholdID);
            var outlineThickness = source.sharedMaterial.GetFloat(OutlineThicknessID);

            _renderer.GetPropertyBlock(_properties);
            _properties.SetColor(BaseColorID, baseColor +  0.25f * Rainbow(Time.time * 1.5f));
            _properties.SetColor(ShadeColorID, shadeColor +  0.25f * Rainbow(Time.time * 1.5f));
            _properties.SetColor(OutlineColorID, outlineColor +  0.25f * Rainbow(Time.time * 1.5f));
            _properties.SetFloat(ShadeThresholdID, shadeThreshold);
            _properties.SetFloat(OutlineThicknessID, outlineThickness);
            _properties.SetFloat(AlphaID, 0.8f);
            _renderer.SetPropertyBlock(_properties);

            FadeOut(0.5f);
        }

        Color Rainbow(float t)
        {
            Vector3 phase = new(0f, 0.666667f, 0.333333f);

            return new Color(
                Mathf.Clamp01(Mathf.Abs(Mathf.Repeat(t + phase.x, 1f) * 6f - 3f) - 1f),
                Mathf.Clamp01(Mathf.Abs(Mathf.Repeat(t + phase.y, 1f) * 6f - 3f) - 1f),
                Mathf.Clamp01(Mathf.Abs(Mathf.Repeat(t + phase.z, 1f) * 6f - 3f) - 1f)
            );
        }

        private void FadeOut(float duration)
        {
            DOTween.To(
                () => _properties.GetFloat(AlphaID),
                x =>
                {
                    _properties.SetFloat(AlphaID, x);
                    _renderer.SetPropertyBlock(_properties);
                },
                0f,
                duration
            ).OnComplete(OnFadeOutComplete);
        }

        private void OnFadeOutComplete()
        {
            OnFadedOut?.Invoke();
        }
    }
}
