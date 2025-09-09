using System.Collections.Generic;
using DevKit.Scope.Container.Installers;

namespace DevKit.Scope.Api
{
    public interface IModuleProvider
    {
        public List<TypeData> GetInstallData();
    }
}