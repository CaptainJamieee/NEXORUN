using UnityEngine;

namespace Game.Components
{   
    [RequireComponent(typeof(Collider))]
    public class PlayerCollisionHandler : MonoBehaviour
    {   
        private Collider _collider;

        private void Awake()
        {
            _collider = GetComponent<Collider>();
        }

        private void OnTriggerEnter(Collider other)
        {
            Vector3 min = other.bounds.min;
            Vector3 max = other.bounds.max;
            Vector3 center = _collider.bounds.center;
            float shrink = 0.1f;

            bool aligned = center.x - shrink > min.x &&
                center.x + shrink < max.x;

            Debug.Log(aligned ? "Center" : "Side");
        }
    }
}
    