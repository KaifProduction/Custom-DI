using System.Collections.Generic;
using DevKit.Scope.Api;
using UnityEngine;

namespace DevKit.Scope.Container.Installers
{
    public abstract class MonoScopeInstaller : MonoBehaviour, IModuleProvider
    {
        
        public abstract List<TypeData> GetInstallData();
    }
}