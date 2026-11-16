using Unity.Cinemachine;

namespace Game.Enums
{
    public enum CameraType
    {
        Base,
        Test
    }

    public struct CameraAggregate
    {
        public CinemachineCamera baseCamera;
        public CinemachineCamera testCamera;
    }
}