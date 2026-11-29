using System.Collections.Generic;
using Game.Core.Abstractions;
using Game.Components;
using UnityEngine;
using System;

namespace Game.Configs
{
    public class VFXConfig : ScriptableObject
    {
        public Afterimage afterimagePrefab;
        public GameObject floorCubePrefab;
    }
}
