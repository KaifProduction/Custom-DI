using System;
using System.Collections.Generic;
using DevKit.Scope.Api;
using DevKit.Scope.Container.Installers;
using DevKit.Scope.Mono;
using DevKit.Scope.Utilities.Binding;
using UnityEngine;

namespace DevKit.Scope.Container
{
    public class ScopeContainer : MonoBehaviour, IScopeContainer
    {
        [SerializeField] private bool _runChildScopes = true;
        [SerializeField] private bool _canRunByParent;
        
        public bool canRunByParent => _canRunByParent;

        private bool _scanned = false;
        
        private ScopeBindings binds { get; } =  new ();
        private Dictionary<Type, object> _modules = new();
        private List<ScopeMonoModel> _models  = new();
        private List<IScopeContainer> _childContainers = new();
        private List<IScopeContainer> _parentContainers = new();

        public void Scan()
        {
            if(_scanned)
                return;
            
            _scanned = true;
            
            foreach (var installer in GetComponents<IModuleProvider>())
            {
                foreach (var data in installer.GetInstallData())
                    AddModule(data.type, data.instance);
            }

            foreach (var installer in GetComponents<IScopeInstaller>())
                installer.Install();
            
            ScanParent(transform);
            ForEachChild(x=>x.Scan());
        }

        public void Bind()
        {
            binds.BindAll(_parentContainers);
            ForEachChild(x=>x.Bind());
            
            foreach (var model in _models)
                model.Initialize();
        }

        public void Run()
        {
            foreach (var model in _models)
                model.StartMono();
            
            ForEachChild(x=>x.Run());
        }

        public void AddChild(IScopeContainer container)
        {
            _childContainers.Add(container);
        }

        public bool Contains(Type type)
        {
            if (_modules.ContainsKey(type))
                return true;
            
            foreach (var container in _parentContainers)
                if (container.Contains(type))
                    return true;

            return false;
        }

        public object Get(Type type)
        {
            if (_modules.TryGetValue(type, out var value))
                return value;
            
            foreach (var container in _parentContainers)
                if(container.Contains(type))
                    return container.Get(type);

            var global = Container.Get(type);
            return global;
        }

        public void AddParentContainer(IScopeContainer parentContainer)
        {
            _parentContainers.Add(parentContainer);
        }
        
        private void ScanParent(Transform parent)
        {
            if (CanCheckParent(parent.gameObject) == false)
                return;
            ScanChild(parent.gameObject);
            
            if(parent.childCount <= 0)
                return;
            
            for (int i = 0; i < parent.childCount; i++)
                ScanParent(parent.GetChild(i));
        }
        
        public bool CanCheckParent(GameObject target)
        {
            if (target.TryGetComponent(out IScopeContainer container))
            {
                if (container == (IScopeContainer)this)
                {
                    return true;
                }
                container.AddParentContainer(this);
                _childContainers.Add(container);
                return false;
            }
            
            return true;
        }
        
        public void ScanChild(GameObject target)
        {
            if (target.TryGetComponent(out ScopeMono mono))
            {
                _models.Add(mono.scopeMonoModel);
            }
            
            foreach (var component in target.GetComponents<MonoBehaviour>())
            {
                if (component is IModule module)
                {
                    var type = BindingUtility.GetModuleType(module);
                    AddModule(type, module);
                }
                binds.Add(component);
            }
        }
        
        public void AddModule(Type type, object module)
        {
            if (_modules.ContainsKey(type))
            {
                Debug.LogError($"Module {type} already added");
                return;
            }
            _modules.Add(type, module);
        }
        
        private void ForEachChild(List<IScopeContainer> containersSource, Action<IScopeContainer> action)
        {
            foreach (var container in containersSource)
                if (container != (IScopeContainer)this && container.canRunByParent)
                    action(container);
        } 
        
        private void ForEachChild(Action<IScopeContainer> action)
        {
            ForEachChild(_childContainers, action);
        } 
    }
}