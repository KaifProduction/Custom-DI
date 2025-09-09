using System;
using System.Reflection;

namespace DevKit.Scope.Utilities.Fields
{
    public class PropertyBindInfo: BindInfo
    {
        public override Type FieldType => _fieldInfo.PropertyType;
            
        private PropertyInfo _fieldInfo;
            
        public PropertyBindInfo(PropertyInfo fieldInfo)
        {
            _fieldInfo = fieldInfo;
        }
            
        public override void SetValue(object obj, object value)
        {
            _fieldInfo.SetValue(obj, value);
        }
    }
}