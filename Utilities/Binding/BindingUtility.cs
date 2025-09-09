using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using DevKit.Scope.Api;
using DevKit.Scope.Utilities.Fields;
using UnityEngine;

namespace DevKit.Scope.Utilities.Binding
{
    public static class BindingUtility
    {
        public static Type GetModuleType(IModule module)
        {
            var type = module.GetType();
            var interfaceType = typeof(IModule);
            while (type.BaseType != null && interfaceType.IsAssignableFrom(type.BaseType))
            {
                type = type.BaseType;
            }
            return type;
        }

        public static IEnumerable<BindField> GetFieldsToBind(GameObject go)
        {
            var result = new List<BindField>();
            if (!go)
                return result;

            foreach (var component in go.GetComponents<MonoBehaviour>())
                result.AddRange(GetFieldsToBind(component).Select(x => new BindField(component, x)));
            return result;
        }
        
        public static IEnumerable<BindInfo> GetFieldsToBind(object component)
        {
            if (component == null)
                return new List<BindInfo>();
            
            var result = new List<BindInfo>();
            result.AddRange(GetFields(component));
            result.AddRange(GetProperties(component));

            return result;
        }

        private static IEnumerable<BindInfo> GetFields(object component)
        {
            var type = component.GetType();
            var fields = new List<FieldInfo>();
            while (type != null)
            {
                fields.AddRange(
                    type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy| BindingFlags.Public | BindingFlags.GetProperty)
                    );
                type = type.BaseType;
            }

            return fields.Where(field => Attribute.IsDefined(field, typeof(BindAttribute))).Select(x=>new FieldBindInfo(x));
        }
        
        private static IEnumerable<BindInfo> GetProperties(object component)
        {
            var type = component.GetType();
            var properties = new List<PropertyInfo>();
            while (type != null)
            {
                properties.AddRange(
                    type.GetProperties(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy| BindingFlags.Public | BindingFlags.GetProperty)
                );
                type = type.BaseType;
            }
            
            return properties.Where(field => Attribute.IsDefined(field, typeof(BindAttribute)) && field.CanWrite).Select(x=>new PropertyBindInfo(x));
        }
    }
}