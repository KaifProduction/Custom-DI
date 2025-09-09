using System;
using System.Reflection;

namespace DevKit.Scope.Utilities.Fields
{
    public class FieldBindInfo: BindInfo
    {
        public override Type FieldType => _fieldInfo.FieldType;
        private FieldInfo _fieldInfo;
            
        public FieldBindInfo(FieldInfo fieldInfo)
        {
            _fieldInfo = fieldInfo;
        }

        public override void SetValue(object obj, object value)
        {
            _fieldInfo.SetValue(obj, value);
        }
    }
}