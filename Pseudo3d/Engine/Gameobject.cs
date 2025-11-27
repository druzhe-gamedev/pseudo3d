using System;
using System.Collections.Generic;
using Pseudo3d.Engine.Components;

namespace Pseudo3d.Engine
{
    class Gameobject
    {
        public bool Enabled { get; set; } = true;
        public Transform Transform { get; set; } = new Transform();
        public Dictionary<Type, Component> Components { get; } = new Dictionary<Type, Component>();

        public T AddComponent<T>(Component component) where T : Component
        {
            Type type = typeof(T);

            if (Components.ContainsKey(type))
                return (T)Components[type];

            Components[type] = component;

            return (T)component;
        }

        public bool TryGetComponent<T>(out T specificComponent) where T : Component
        {
            specificComponent = null;

            if (!Components.TryGetValue(typeof(T), out Component component))
                return false;

            specificComponent = (T)component;
            return true;
        }
    }
}
