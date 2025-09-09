namespace DevKit.Scope.Api
{
    public interface IBind
    {
        public void Bind();
    }
    public interface IAwake
    {
        public void OnAwake();
    }
    
    public interface IStart
    {
        public void OnStart();
    }
    
    public interface IOnEnable
    {
        public void OnActivate();
    }
    
    public interface IUpdate
    {
        public void OnUpdate();
    }
    
    public interface IOnDisable
    {
        public void OnDeactivate();
    }
}