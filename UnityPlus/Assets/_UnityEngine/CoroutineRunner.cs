using System;
using UnityEngine.Events;

namespace UnityEngine
{
    public class CoroutineRunner : MonoBehaviour
    {
        [Serializable]
        public class CoroutineAction : UnityEvent<MonoBehaviour> { }

        public CoroutineAction Coroutines;

        [field: SerializeField]
        public bool RunOnStart { get; set; } = false;

        public void StartCoroutines()
        {
            Coroutines.Invoke( this );
        }

        void Start()
        {
            if( RunOnStart )
            {
                StartCoroutines();
            }
        }
    }
}