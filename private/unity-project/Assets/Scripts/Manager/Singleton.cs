using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    protected virtual bool useDontDestroyOnLoad
    {
        get { return false; }
    }

    protected static T instance;
    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindExistingInstance();

                if (instance == null && !typeof(T).IsAbstract)
                {
                    GameObject obj = new GameObject(typeof(T).Name);
                    instance = obj.AddComponent<T>();
                }
            }
            return instance;
        }
    }

    private static T FindExistingInstance()
    {
#if UNITY_2023_1_OR_NEWER
        return FindFirstObjectByType<T>();
#else
        return FindObjectOfType<T>();
#endif
    }

    public virtual void Awake()
    {
        if (instance != null && instance != this)
        {
            Debug.Log($"[Singleton] {typeof(T).Name} instance already exists. Destroying duplicate.");
            Destroy(gameObject);
            return;
        }

        instance = this as T;

        Debug.Log($"[Singleton] {typeof(T).Name} Awake" +
                  (useDontDestroyOnLoad ? " with DontDestroyOnLoad" : " without DontDestroyOnLoad"));

        if (useDontDestroyOnLoad)
        {
            // 🔥 root 오브젝트가 아니면 먼저 루트로 올려 놓고
            if (transform.parent != null)
                transform.SetParent(null);

            DontDestroyOnLoad(gameObject);
        }
    }
}
