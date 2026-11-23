using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

public class StartTimeline : MonoBehaviour
{
    private PlayableDirector triggerTimeline;
    void Start()
    {
        triggerTimeline = GetComponent<PlayableDirector>();
    }
    void Update()
    {
        if (Keyboard.current.wKey.wasReleasedThisFrame)
        {
            triggerTimeline.Play();
        }
    }
}
