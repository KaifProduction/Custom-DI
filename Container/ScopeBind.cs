using System;
using DevKit.Scope.Api;
using DevKit.Scope.Utilities.Binding;

namespace DevKit.Scope.Container
{
    public class ScopeBind
    {
        public BindField field;
        public bool initialized = false;
        public Type targetType => field.field.FieldType;
        
        public ScopeBind(BindField field)
        {
            this.field = field;
        }

        public void Initialize(IScopeContainer container)
        {
            Initialize(container.Get(targetType));
        }
        
        public void Initialize(object module)
        {
            if(module == null)
                return;
            field.field.SetValue(field.component, module);
            initialized = true;
        }
    }
}