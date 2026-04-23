using System.Collections.Generic;
using UnityEngine;

namespace ShootEmUp
{
    public interface IPool<T> where T : IPoolable
    {
        int MaxSize { get; }
        
        Transform Container { get; }
        
        IReadOnlyCollection<T> ActiveObjects { get; }
        
        bool IsEmpty { get; }
        
        void Warmup(int count);
        
        T Spawn(Vector3 position, Quaternion rotation);
        
        void Despawn(T poolable);
    }
}