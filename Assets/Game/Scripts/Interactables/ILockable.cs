namespace Game.Scripts.Interactables
{
    public interface ILockable
    {
        bool IsLocked { get; }
        bool TryUnlock();
    }
}