namespace Game.Scripts
{
    public interface ILockable
    {
        bool IsLocked { get; }
        bool TryUnlock();
    }
}