using System;
using DevKit.Scope.Utilities.Fields;

namespace DevKit.Scope.Utilities.Binding
{
    public struct BindField : IEquatable<BindField>
    {
        public object component { get; }
        public BindInfo field { get; }
            
        public BindField(object component, BindInfo field)
        {
            this.component = component;
            this.field = field;
        }

        public bool Equals(BindField other)
        {
            return Equals(component, other.component) && Equals(field, other.field);
        }

        public override bool Equals(object obj)
        {
            return obj is BindField other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(component, field);
        }
    }
}