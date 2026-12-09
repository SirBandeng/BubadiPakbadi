public interface IHazardReceiver
{
    bool IsAlive { get; }
    void OnCaughtByGhost(string ghostName);
}