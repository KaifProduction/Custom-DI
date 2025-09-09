using System;
using DevKit.Scope.Api;

namespace DevKit.Scope.Container.Installers
{
    public struct TypeData
    {
        public Type type { get; }
        public IModule instance { get; }

        public TypeData(Type type, IModule instance)
        {
            this.type = type;
            this.instance = instance;
        }
    }
}