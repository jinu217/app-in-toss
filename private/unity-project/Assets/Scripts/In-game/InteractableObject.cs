using System.Collections;
using UnityEngine;

public abstract class InteractableObject : MonoBehaviour
{
    [SerializeField]
    protected float maxHealth = 100f;

    [SerializeField]
    protected float releaseDelay = 0f;

    protected float currentHealth;
    protected bool isAlive;

    protected PoolAble poolAble;
    private Vector3 initialScale;

    protected virtual void Awake()
    {
        poolAble = GetComponent<PoolAble>();
        initialScale = transform.localScale;
    }

    protected virtual void OnEnable()
    {
        currentHealth = Mathf.Max(1f, maxHealth);
        isAlive = true;
        transform.localScale = initialScale;
    }

    protected virtual void OnDisable()
    {
        StopAllCoroutines();
    }

    public bool IsAlive => isAlive;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    public virtual void ApplyDamage(float amount)
    {
        if (!isAlive || amount <= 0f)
        {
            return;
        }

        currentHealth -= amount;
        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            isAlive = false;
            if (VibratorButton.isvibrationOn)
            {
                Haptics.Generate("tickWeak");
            }
            OnFelled();
            BackgroundManager.Instance.UpdateBackgroundState(true);//tree가 쓰러질 때 다음 배경으로 전환
        }
    }
    

    protected virtual void OnFelled()
    {
        if (TreeHPUIManager.Instance != null)
            TreeHPUIManager.Instance.HideImmediately();
        
        if (TreeHPUIManager.Instance != null)
            TreeHPUIManager.Instance.ShowZeroThenFadeOut();

        if (releaseDelay > 0f)
        {
            StartCoroutine(ReleaseAfterDelay(releaseDelay));
        }
        else
        {
            ReleaseToPool();
        }
    }

    protected void ReleaseToPool()
    {
        if (poolAble != null)
        {
            poolAble.ReleaseObject();
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    private IEnumerator ReleaseAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        ReleaseToPool();
    }
}
