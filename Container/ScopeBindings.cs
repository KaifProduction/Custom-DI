using System.Collections.Generic;
using System.Linq;
using DevKit.Scope.Api;
using DevKit.Scope.Utilities.Binding;
using UnityEngine;

namespace DevKit.Scope.Container
{
    public class ScopeBindings
    {
        public List<ScopeBind> binds { get; } = new();

        public void Add(MonoBehaviour component)
        {
            foreach (var field in BindingUtility.GetFieldsToBind(component))
                binds.Add(new ScopeBind(new BindField(component, field)));
        }

        public void BindAll(List<IScopeContainer> containers)
        {
            foreach (var bind in binds)
            {
                if(bind.initialized)
                    return;

                var global = Container.Get(bind.targetType);
                if (global != null)
                {
                    bind.Initialize(global);
                    continue;
                }
                
                foreach (var container in containers)
                {
                    if (container.Contains(bind.targetType))
                    {
                        bind.Initialize(container);
                        break;
                    }
                }
            }
        }
        
        
    }
}