using System.Collections.Generic;
using Game.Core.Abstractions;
using Game.Components;
using UnityEngine;
using System;

namespace Game.Configs
{
    [CreateAssetMenu(fileName = "SurroundingConfig", menuName = "Configs/SurroundingConfig")]
    public class SurroundingConfig : ScriptableObject
    {   
        [SerializeField] private Dictionary<string, Surrounding> _surroundings;

        public Surrounding GetSurroundingByName(string name)
        {
            _surroundings.TryGetValue(name, out Surrounding surrounding);

            if (surrounding == null) throw new NullReferenceException($"Surrounding prefab wasn't found: '{name}'");
            return surrounding;
        }
    }
}
