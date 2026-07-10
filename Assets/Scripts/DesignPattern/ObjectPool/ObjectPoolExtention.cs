using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ObjectPoolPattern
{
    public static class ObjectPoolExtention
    {
        public static void PushToPool<T>(this GameObject gameObject, GroupPool groupPool, T component) where T : class
        {
            ObjectPool<T>.PushToPool(groupPool, gameObject, component);
        }
        public static void PushToPool(this GameObject gameObject, GroupPool groupPool)
        {
            ObjectPool<Component>.PushToPool(groupPool, gameObject, null);
        }
        public static GameObject GetFromPool(this GameObject gameObject, GroupPool groupPool)
        {
            PooledObject<Component> pooledObject = ObjectPool<Component>.GetFromPool(groupPool, gameObject, null);
            return pooledObject?.PooledGameObject;
        }
        public static PooledObject<T> GetFromPool<T>(this GameObject gameObject, GroupPool groupPool, T component) where T : class
        {
            return ObjectPool<T>.GetFromPool(groupPool, gameObject, component);
        }
    }
}
