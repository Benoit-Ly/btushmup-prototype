using System.Collections;
using UnityEngine;

public class LocalFreezeFrameManager : MonoBehaviour
{
    static private LocalFreezeFrameManager m_Instance;
    static public LocalFreezeFrameManager Instance
    {
        get { return m_Instance; }
    }

    private void Awake()
    {
        if (LocalFreezeFrameManager.Instance)
        {
            Destroy(gameObject);
            return;
        }

        m_Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    public void TriggerLocalFreezeFrame(GameObject animatedObject, float duration)
    {
        Animator animator = animatedObject.GetComponent<Animator>();
        if (animator)
        {
            StartCoroutine(FreezeObjectFrames(animator, duration));
        }
    }

    IEnumerator FreezeObjectFrames(Animator animator, float duration)
    {
        float normalSpeed = animator.speed;
        animator.speed = 0f;

        float durationInSeconds = duration / 1000f;
        yield return new WaitForSeconds(durationInSeconds);

        animator.speed = normalSpeed;
    }
}
