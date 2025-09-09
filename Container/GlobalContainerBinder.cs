using DevKit.Scope.Api;
using DevKit.Scope.Mono;
using UnityEngine;

namespace DevKit.Scope.Container
{
    public class GlobalContainerBinder : ScopeMono, IBind
    {
        [SerializeField] private ScopeContainer _scope;
        
        private void OnDestroy()
        {
            GlobalContainer.instance.Remove(_scope);
        }

        public void Bind()
        {
            GlobalContainer.instance.Add(_scope);  
        }
    }
}