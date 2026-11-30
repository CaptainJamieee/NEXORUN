using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

namespace Game.Settings
{
    [CreateAssetMenu(fileName = "GameSettings", menuName = "Settings/GameSettings")]
    public class GameSettings : ScriptableObject
    {   
        public bool ReduceMotionSickness 
        {
            get => _reduceMotionSickness;
            set
            {
                _reduceMotionSickness = value;
                ReduceMotionSicknessChanged?.Invoke(value);
            }
        }
        [SerializeField] private bool _reduceMotionSickness;

        public event Action<bool> ReduceMotionSicknessChanged;
    }
}