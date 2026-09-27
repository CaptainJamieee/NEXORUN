namespace Game.Core.Abstractions
{
    public interface IPlayerLocomotion
    {
        int CurrentLane {get;}
        int PreviousLane {get;}
        int TargetLane {get;}
    }
}