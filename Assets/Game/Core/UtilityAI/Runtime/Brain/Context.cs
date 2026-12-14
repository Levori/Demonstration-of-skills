using System;
using System.Collections.Generic;
using UnityEngine;

namespace UtilityAI
{
    public class Context
    {
        private readonly Dictionary<string, object> _data = new();
        private readonly Dictionary<Type, object> _components = new();

        public Context(params object[] args)
        {
            foreach (var arg in args)
            {
                if(arg is Component)
                    AddComponent(arg);
                else
                    throw new Exception($"type {arg} does not contain component");
            }
        }

        public T GetData<T>(string key)
        {
            return _data.TryGetValue(key, out var value) ? (T)value : default;
        }

        public void SetData(string key, object value)
        {
            _data[key] = value;
        }
        
        public T GetComponent<T>() where T : Component
        {
            return (T)_components[typeof(T)];
        }

        public void AddComponent<T>(T component)
        {
            _components.Add(component.GetType(), component);
        }
    }
}