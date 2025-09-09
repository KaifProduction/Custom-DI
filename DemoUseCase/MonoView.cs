using DevKit.Scope.Api;
using DevKit.Scope.Mono;
using DevKit.Scope.Utilities.Binding;

namespace DevKit.Scope.DemoUseCase
{
    public class MonoView : ScopeMono, IBind, IAwake, IStart, IUpdate
    {
        [Bind] public IService service { get; private set; }
        // or [Bind] private IService _service;
        
        
        //Работает только если родительский контейнер запущен
        public void Bind()
        {
        }
        
        public void OnAwake()
        {
        }

        public void OnStart()
        {
        }

        public void OnUpdate()
        {
        }
        
    }
}