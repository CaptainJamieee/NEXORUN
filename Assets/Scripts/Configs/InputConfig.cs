using System.Collections.Generic;
using Game.Core.Abstractions;
using Game.Components;
using UnityEngine;
using System;

namespace Game.Configs
{
    [CreateAssetMenu(fileName = "InputConfig", menuName = "Configs/InputConfig")]
    public class InputConfig : ScriptableObject
    {   
        // TOUCH
        public float minimumSwipeDistance = 0.5f;
        public float maximumSwipeTime = 1f;
    }
}
