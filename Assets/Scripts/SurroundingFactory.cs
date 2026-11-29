using System;
using Game.Configs;
using Game.Core.Abstractions;
using UnityEngine;

namespace Game.Factories
{
    public class SurroundingFactory : ISurroundingFactory
    {
        private readonly SurroundingConfig _config;

        public SurroundingFactory(SurroundingConfig config)
        {   
            if (config == null) throw new NullReferenceException("config");

            _config = config;
        }

        public ISurrounding SpawnSurrounding(string name, Vector3 position)
        {
            var prefab = _config.GetSurroundingByName(name);
            if (prefab == null) return null;

            var instance = UnityEngine.Object.Instantiate(prefab, position, Quaternion.identity);
            return instance;
        }
    }
}