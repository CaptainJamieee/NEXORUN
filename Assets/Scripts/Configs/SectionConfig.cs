using System.Collections.Generic;
using Game.Core.Abstractions;
using Game.Components;
using UnityEngine;
using System;

namespace Game.Configs
{
    [CreateAssetMenu(fileName = "SectionConfig", menuName = "Configs/SectionConfig")]
    public class SectionConfig : ScriptableObject
    {   
        [SerializeField] private Dictionary<string, Section> _sections;

        public Section GetSectionByName(string name)
        {
            _sections.TryGetValue(name, out Section section);

            if (section == null) throw new NullReferenceException($"Section prefab wasn't found: '{name}'");
            return section;
        }
    }
}
