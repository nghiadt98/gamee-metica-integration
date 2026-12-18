namespace SOA
{
    public interface IEntity
    {
        void BindVariable();
        void ListenEvents();
        void Initialize();
        
        void Tick();
        void LateTick();
        void FixedTick();
        
        void DoEnable();
        void DoDisable();
        void StopListenEvents();
        void UnbindVariable();
        void CleanUp();
    }
}