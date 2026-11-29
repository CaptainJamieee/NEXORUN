using UnityEngine;

namespace Game.Misc
{
    public class CopyTransform : MonoBehaviour
    {
        [SerializeField] private Transform copyTransform;

        private Transform _transform;

        private void Awake()
        {
            _transform = transform;
        }

        private void Update()
        {
            if (copyTransform == null) return;

            _transform.SetPositionAndRotation(copyTransform.position, copyTransform.rotation);
        }
    }
}
