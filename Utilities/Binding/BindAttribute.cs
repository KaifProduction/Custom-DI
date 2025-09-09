using System;

namespace DevKit.Scope.Utilities.Binding
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public class BindAttribute : Attribute
    {
        public object PlaceholderValue { get; }

        public BindAttribute(object placeholderValue = null)
        {
            PlaceholderValue = placeholderValue;
        }
    }
}