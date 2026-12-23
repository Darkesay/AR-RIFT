// SPDX-License-Identifier: Apache-2.0
using System;
using System.Collections.Generic;

namespace ARRift.Core
{
    /// <summary>
    /// Minimal explicit service locator to keep cross-assembly wiring deterministic
    /// without relying on fragile FindObjectOfType calls.
    /// </summary>
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> Services = new Dictionary<Type, object>();

        public static void Register<T>(T instance) where T : class
        {
            if (instance == null)
            {
                throw new ArgumentNullException(nameof(instance));
            }

            Services[typeof(T)] = instance;
        }

        public static void Unregister<T>() where T : class
        {
            Services.Remove(typeof(T));
        }

        public static T Resolve<T>() where T : class
        {
            if (Services.TryGetValue(typeof(T), out object service))
            {
                return (T)service;
            }

            throw new InvalidOperationException($"Service of type {typeof(T).Name} is not registered in ServiceLocator.");
        }

        public static bool TryResolve<T>(out T instance) where T : class
        {
            if (Services.TryGetValue(typeof(T), out object service))
            {
                instance = (T)service;
                return true;
            }

            instance = null;
            return false;
        }

        public static void Clear()
        {
            Services.Clear();
        }
    }
}
