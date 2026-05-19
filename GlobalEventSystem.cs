using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;


public class GlobalEventSystem : MonoBehaviour
{
    void Awake()
    {
        DontDestroyOnLoad(gameObject);

        if (GetComponent<EventSystem>() == null)
        {
            gameObject.AddComponent<EventSystem>();
            gameObject.AddComponent<InputSystemUIInputModule>();
        }
    }
}
