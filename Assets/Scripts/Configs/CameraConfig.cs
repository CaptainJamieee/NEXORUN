using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

namespace Game.Configs
{
    [CreateAssetMenu(fileName = "CameraConfig", menuName = "Configs/CameraConfig")]
    public class CameraConfig : ScriptableObject // NOT USED -- TO BE DEPRECATED
    {   
        [SerializeField] private Dictionary<CameraType, CinemachineCamera> _cameras;

        public CinemachineCamera GetCamera(CameraType type)
        {
            _cameras.TryGetValue(type, out CinemachineCamera camera);

            if (camera == null) throw new NullReferenceException($"Camera wasn't found: '{type}'");
            return camera;
        }
    }
}