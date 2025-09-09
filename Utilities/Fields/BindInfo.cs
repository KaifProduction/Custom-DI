using System;

namespace DevKit.Scope.Utilities.Fields
{
    public abstract class BindInfo
    {
        public abstract Type FieldType { get; }
        public abstract void SetValue(object obj, object value);
    }
}