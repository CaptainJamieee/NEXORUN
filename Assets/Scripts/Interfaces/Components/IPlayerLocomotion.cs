using System;

namespace Game.Core.Abstractions
{
    public interface IPlayerLocomotion
    {
        bool IsGrounded {get;}
        float VertVelocity {get;}

        event Action OnLaneSwitchBegin;
        event Action OnLaneSwitchEnd;
        event Action OnCrouchBegin;
        event Action OnCrouchEnd;
        event Action OnCrouchImpulse;
        event Action OnJump;
        event Action OnLanding;

        event Action<bool> OnIsGroundedChanged;
    }
}