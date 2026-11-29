using System;
using System.Collections.Generic;
using DG.Tweening;
using Game.Configs;
using Game.Core.Abstractions;
using UnityEngine;
using VContainer.Unity;

namespace Game.Systems
{
    public class VFXManager : IVFXManager, ITickable
    {   
        private List<Afterimage> _afterimages;

        private readonly VFXConfig _config;

        public VFXManager(VFXConfig config)
        {
            if (config == null) throw new NullReferenceException("config");

            _config = config;

            _afterimages = new();
        }

        public void Tick()
        {
            float delta = Time.deltaTime;

            // MOVE AFTERIMAGES
            foreach (Afterimage v in _afterimages)
            {
                if (v == null) return;

                float movement = 1 * delta;
                v.Position = new(v.Position.x, v.Position.y, v.Position.z - movement);
            }
        }

        public void SpawnAfterimage(SkinnedMeshRenderer source, Vector3 position)
        {
            Afterimage clone = UnityEngine.Object.Instantiate(_config.afterimagePrefab);

            clone.OnFadedOut += () => {
                if (_afterimages.Contains(clone)) _afterimages.Remove(clone);
                UnityEngine.Object.Destroy(clone.gameObject);
            };

            _afterimages.Add(clone);

            clone.Spawn(source);
        }

        public void AssimilateSectionCubes(Transform area, int rows, float tweenDuration, float rowDelay)
        {   
            Vector3 cubeScale = new(area.lossyScale.x / 3, area.lossyScale.y, area.lossyScale.z / rows);
            float targetY = area.position.y;
            float lastZ = area.position.z - (area.lossyScale.z / 2);

            for (int i = 0; i < rows; i++)
            {
                float cubeZ = lastZ + (cubeScale.z / 2);

                Vector3 cubeCenterPos = new(area.position.x, area.position.y - UnityEngine.Random.Range(20.0f, 30.0f), cubeZ); 
                GameObject cubeCenter = UnityEngine.Object.Instantiate(_config.floorCubePrefab, cubeCenterPos, Quaternion.identity, area.parent);
                cubeCenter.transform.localScale = cubeScale;
                cubeCenter.transform.DOMoveY(targetY, tweenDuration).SetDelay(rowDelay * i);

                Vector3 cubeLeftPos = new(area.position.x - cubeScale.x, area.position.y - UnityEngine.Random.Range(20.0f, 30.0f), cubeZ); 
                GameObject cubeLeft = UnityEngine.Object.Instantiate(_config.floorCubePrefab, cubeLeftPos, Quaternion.identity, area.parent);
                cubeLeft.transform.localScale = cubeScale;
                cubeLeft.transform.DOMoveY(targetY, tweenDuration).SetDelay(rowDelay * i);

                Vector3 cubeRightPos = new(area.position.x + cubeScale.x, area.position.y - UnityEngine.Random.Range(20.0f, 30.0f), cubeZ); 
                GameObject cubeRight = UnityEngine.Object.Instantiate(_config.floorCubePrefab, cubeRightPos, Quaternion.identity, area.parent);
                cubeRight.transform.localScale = cubeScale;
                cubeRight.transform.DOMoveY(targetY, tweenDuration).SetDelay(rowDelay * i);

                lastZ += cubeScale.z;
            }
        }
    }
}