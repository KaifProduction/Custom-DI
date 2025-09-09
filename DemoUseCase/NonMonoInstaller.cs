using System.Collections.Generic;
using DevKit.Scope.Api;
using DevKit.Scope.Container.Installers;
using UnityEngine;

namespace DevKit.Scope.DemoUseCase
{
    public interface IService : IModule
    {
        public void DoSomething();
    }
    
    public class Service : IService
    {
        public void DoSomething()
        {
        }
    }
    
    public class NonMonoInstaller : MonoScopeInstaller
    {
        public override List<TypeData> GetInstallData()
        {
            return new List<TypeData>()
            {
                new (typeof(IService), new Service())
            };
        }
    }
}