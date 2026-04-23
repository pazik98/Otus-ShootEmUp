using System.Collections.Generic;
using UnityEngine;

namespace ShootEmUp
{
    public class ObjectPool : IPool<GameObject>
    {
        private readonly int _maxSize;
        private readonly GameObject _prefab;
        private readonly Transform _container;

        private readonly Queue<GameObject> _queue;
        private readonly HashSet<GameObject> _activeObjects;

        public ObjectPool(int maxSize, GameObject prefab, Transform container)
        {
            _maxSize = maxSize;
            _prefab = prefab;
            _container = container;
            _queue = new Queue<GameObject>(_maxSize);
            _activeObjects = new HashSet<GameObject>(_maxSize);
        }
        
        public int MaxSize => _maxSize;

        public Transform Container => _container;

        public IReadOnlyCollection<GameObject> ActiveObjects => _activeObjects;
        
        public int Count => _queue.Count + _activeObjects.Count;

        public bool IsEmpty => Count == 0;

        public void Warmup(int count)
        {
            if (count <= Count)
            {
                return;
            }
            
            for (var i = 0; i < count - Count; i++)
            {
                CreateObject();
            }
        }

        public GameObject Spawn(Vector3 position, Quaternion rotation)
        {
            if (_queue.Count == 0)
            {
                CreateObject();
            }
            
            var newObject = _queue.Dequeue();
            newObject.transform.position = position;
            newObject.transform.rotation = rotation;
            newObject.gameObject.SetActive(true);
            _activeObjects.Add(newObject);
            return newObject;
        }

        private void CreateObject()
        {
            if (Count >= _maxSize)
            {
                throw new System.InvalidOperationException("Pool is full!");
            }
            
            var newObject = Object.Instantiate(_prefab, _container);
            _queue.Enqueue(newObject);
        }
        

        public void Despawn(GameObject gameObj)
        {
            gameObj.SetActive(false);
            _activeObjects.Remove(gameObj);
            _queue.Enqueue(gameObj);
        }
    }
}