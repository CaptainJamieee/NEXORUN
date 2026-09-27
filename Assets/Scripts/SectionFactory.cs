using System;
using Game.Configs;
using Game.Core.Abstractions;
using UnityEngine;

namespace Game.Factories
{
    public class SectionFactory : ISectionFactory
    {
        private readonly SectionConfig _config;

        public SectionFactory(SectionConfig config)
        {   
            if (config == null) throw new NullReferenceException("config");

            _config = config;
        }

        public ISection SpawnSection(string name, Vector3 position)
        {
            var prefab = _config.GetSectionByName(name);
            if (prefab == null) return null;

            var instance = UnityEngine.Object.Instantiate(prefab, position, Quaternion.identity);
            return instance;
        }
    }
}