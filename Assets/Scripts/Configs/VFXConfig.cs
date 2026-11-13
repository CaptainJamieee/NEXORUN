using System.Collections.Generic;
using Game.Core.Abstractions;
using Game.Components;
using UnityEngine;
using System;

namespace Game.Configs
{
    [CreateAssetMenu(fileName = "VFXConfig", menuName = "Configs/VFXConfig")]
    public class VFXConfig : ScriptableObject
    {
        public Afterimage afterimagePrefab;
    }
}
