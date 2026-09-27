using System;
using UnityEngine;

namespace Game.Misc
{   
    [RequireComponent(typeof(Collider))]
    public class TriggerRelay : MonoBehaviour
    {
        public event Action<Collider> OnRelayTriggerEnter;

        private void OnTriggerEnter(Collider other)
        {
            OnRelayTriggerEnter?.Invoke(other);
        }
    }
}
