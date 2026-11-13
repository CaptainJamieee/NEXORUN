using System;
using System.Collections.Generic;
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
        private readonly ISectionManager _sectionManager;

        public VFXManager(VFXConfig config, ISectionManager sectionManager)
        {
            if (config == null) throw new NullReferenceException("config");

            _config = config;
            _sectionManager = sectionManager ?? throw new NullReferenceException("sectionManager");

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
    }
}