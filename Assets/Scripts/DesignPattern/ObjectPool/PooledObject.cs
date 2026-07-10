using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ObjectPoolPattern
{
    public class PooledObject<T> where T : class
    {
        public GameObject PooledGameObject;
        public T PooledComponent;
        public PooledObject() { }
        public PooledObject(GameObject pooledGameObject, T pooledComponent)
        {
            PooledGameObject = pooledGameObject;
            PooledComponent = pooledComponent;
        }
        public void SetProperty(GameObject pooledGameObject, T pooledComponent)
        {
            this.PooledGameObject = pooledGameObject;
            this.PooledComponent = pooledComponent;
        }
    }
}
