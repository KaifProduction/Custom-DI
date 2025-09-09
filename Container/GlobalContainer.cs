using System;
using System.Collections.Generic;
using DevKit.Scope.Api;
using DevKit.Scope.Container.Installers;
using DevKit.Scope.Utilities.Binding;
using UnityEngine;

namespace DevKit.Scope.Container
{

    public static class Container
    {
        public static T Get<T>() where T : IModule
        {
            return GlobalContainer.instance.Get<T>();
        }
        
        public static object Get(Type type)
        {
            return GlobalContainer.instance.GetGlobal(type);
        }
    }

    public class GlobalContainer : MonoBehaviour
    {
        private Dictionary<Type, IModule> _globalModules = new();

        private static GlobalContainer _instance;
        public static GlobalContainer instance => _instance;

        public List<IScopeContainer> scopes { get; } = new();

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            foreach (var module in gameObject.GetComponentsInChildren<IModule>())
            {
                _globalModules.Add(BindingUtility.GetModuleType(module), module);
            }

            foreach (var installer in gameObject.GetComponentsInChildren<IModuleProvider>())
            {
                foreach (var module in installer.GetInstallData())
                {
                    _globalModules.Add(module.type, module.instance);
                }
            }

        }

        public void Add(IScopeContainer parentContainer)
        {
            scopes.Add(parentContainer);
        }

        public void Remove(IScopeContainer parentContainer)
        {
            scopes.Remove(parentContainer);
        }

        public T Get<T>() where T : IModule
        {
            if (_globalModules.ContainsKey(typeof(T)))
            {
                return (T)_globalModules[typeof(T)];
            }
            foreach (var scope in scopes)
            {
                if (scope.Contains(typeof(T)))
                {
                    return (T)scope.Get(typeof(T));
                }
            }
            return default;
        }

        public object GetGlobal(Type type)
        {
            return _globalModules.GetValueOrDefault(type);
        }
    }
}