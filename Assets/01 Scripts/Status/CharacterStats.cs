using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    [SerializeField] protected BaseStatusSO originData;

    protected AIControllerBase aiController;

    [SerializeField] public StatusData data;
    public Renderer model;
    [SerializeField] protected Color hitColor;
    public event Action<float> OnHealthChanged;
    public event Action OnDeath;


    public GaugeBarUI gaugebarUI;

    protected Coroutine hitCoroutine;

    [SerializeField] private float hitEffectTime = 1f;

    protected virtual void Awake()
    {
        aiController = GetComponent<AIControllerBase>();
        
        if(originData != null)
        {
            data.maxHealth = originData.maxHealth;

            data.currentHealth = data.maxHealth;
            data.moveSpeed = originData.moveSpeed;

        }

        if (gaugebarUI == null)
        {
            ObjectPoolManager.Instance.CreatePool("Pref_110000", transform);

            GameObject obj = ObjectPoolManager.Instance.GetPool("Pref_110000", transform);
            gaugebarUI = obj.GetComponent<GaugeBarUI>();
        }
        
    }

    protected virtual void OnEnable()
    {
        if (gaugebarUI != null)
        {
            gaugebarUI.SetFillPercent(1f);
            OnHealthChanged += gaugebarUI.SetFillPercent;
        }

        StageManager.Instance.OnStageClear -= Revive;
        StageManager.Instance.OnStageClear += Revive;
        StageManager.Instance.OnStageFail -= Revive;
        StageManager.Instance.OnStageFail += Revive;
    }
    protected void Heal()
    {
        data.currentHealth = data.maxHealth;
    }

    protected virtual void Revive()
    {
        Heal();
    }


    public void TakeDamage(Transform instigator, float damageAmount)
    {
        if (hitCoroutine != null)
        {
            StopCoroutine(hitCoroutine);

        }

        //        Debug.Log(data);
        //        if (data == null) return;
        data.currentHealth -= damageAmount;
        data.currentHealth = Mathf.Clamp(data.currentHealth, 0, data.maxHealth);

        Debug.Log("때리는 주체 : " + instigator);
        Debug.Log(data.currentHealth);

        float percent = data.currentHealth / data.maxHealth;
        OnHealthChanged?.Invoke(percent);
        //데미지를 받을때 여기밖에 안거치는거같음
        // UpdateHealthUI(percent);
        if (aiController != null)
        {
            aiController.OnHit(instigator);
        }

        if(data.currentHealth <= 0)
        {
            OnDeath?.Invoke();
            Death();
        }
        else
        {
            hitCoroutine = StartCoroutine(HitEffect(hitEffectTime));
        }
    }
    protected virtual IEnumerator HitEffect(float duration)
    {
        // SkinnedMeshRenderer의 materials를 한 번만 캐싱
        var skinnedRenderer = model.GetComponent<SkinnedMeshRenderer>();
        if (skinnedRenderer == null)
            yield break;

        var materials = skinnedRenderer.materials;

        // 시작 색상 저장
        Color[] originalColors = new Color[materials.Length];
        for (int i = 0; i < materials.Length; i++)
        {
            originalColors[i] = materials[i].color;
            materials[i].color = hitColor;
        }

        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float lerp = Mathf.Clamp01(time / duration);
            Color currentColor = Color.Lerp(hitColor, Color.white, lerp);

            // 실제 재질 인스턴스를 계속 사용하는 것이 중요
            for (int i = 0; i < materials.Length; i++)
                materials[i].color = currentColor;

            yield return null;
        }

        // 완전히 원래 색으로 복원
        for (int i = 0; i < materials.Length; i++)
            materials[i].color = originalColors[i];
    }

    protected virtual void Death()
    {

    }



    private void UpdateHealthUI(float percent)
    {
        gaugebarUI.SetFillPercent(percent);
    }

    public virtual void SetLevelStatus(int level)
    {

    }
}

[Serializable]
public struct StatusData
{
    public float currentHealth;
    public float maxHealth;

    public float moveSpeed;
}