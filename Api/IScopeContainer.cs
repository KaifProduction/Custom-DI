using System;

namespace DevKit.Scope.Api
{
    public interface IScopeContainer
    {
        public bool canRunByParent { get; }
        public void AddParentContainer(IScopeContainer container);
        
        public bool Contains(Type type);
        public object Get(Type type);
        
        public void Scan();
        public void Bind();
        public void Run();
    }
}