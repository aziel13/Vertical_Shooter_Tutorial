using UnityEngine;

namespace DefaultNamespace.Utilities
{
    public class Monobehavior_singleton<T> : MonoBehaviour where T : Monobehavior_singleton<T>
    {
        public static T Instance { get; private set; }

        protected virtual void Awake()
        {
            
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning($"There cannot be multiple instances of {typeof(T).Name}. Duplicate was destroyed.");
                Destroy(gameObject);
                return;
            }

            
            if (Instance == null)
            {

                Instance = this as T;

            }


        }

        protected virtual void OnDestroy()
        {
            if (Instance == this)
            {
                Debug.LogWarning("Monobehavior_singleton destroyed");
                Instance = null;
            }
        }

    }
}