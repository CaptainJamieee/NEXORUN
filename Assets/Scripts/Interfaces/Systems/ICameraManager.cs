using Game.Enums;

namespace Game.Core.Abstractions
{
    public interface ICameraManager
    {
        CameraType CurrentType {get;}

        public void SwitchCamera(CameraType cameraType);
    }
}