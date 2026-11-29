using Unity.Cinemachine;

namespace Game.Enums
{
    public enum CameraType
    {
        Base,
        Menu
    }

    public struct CameraAggregate
    {
        public CinemachineCamera baseCamera;
        public CinemachineCamera menuCamera;
    }
}