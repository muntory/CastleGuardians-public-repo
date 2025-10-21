using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CurrencyPanelUI : MonoBehaviour
{
    [Header("UI 프리팹")]
    [SerializeField] private GameObject currencySlotPrefab;

    [Header("재화 아이콘")]
    [SerializeField] private Sprite goldIcon;
    [SerializeField] private Sprite soulCoinIcon;
    [SerializeField] private Sprite legendaryDustIcon;

    private CurrencySlotUI goldSlot;
    private CurrencySlotUI soulCoinSlot;
    private CurrencySlotUI legendaryDustSlot;

    private void OnEnable()
    {
        InitializeSlots();
        if (StageManager.IsCreatedInstance())
        {
            StageManager.Instance.OnGoldChanged += UpdateGold;
            //StageManager.Instance.OnSoulCoinChanged += UpdateSoulCoin;
            //StageManager.Instance.OnLegendaryDustChanged += UpdateLegendaryDust;
        }
    }

    private void OnDisable()
    {
        if (StageManager.IsCreatedInstance())
        {
            StageManager.Instance.OnGoldChanged -= UpdateGold;
            //StageManager.Instance.OnSoulCoinChanged -= UpdateSoulCoin;
            //StageManager.Instance.OnLegendaryDustChanged -= UpdateLegendaryDust;
        }
    }

    // 슬롯 생성 및 초기화
    private void InitializeSlots()
    {
        // 기존 자식 삭제하고 다시 생성
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        // 일단 재화 3개
        goldSlot = CreateSlot(goldIcon, StageManager.data.Gold);
        soulCoinSlot = CreateSlot(soulCoinIcon, StageManager.data.Gold); // 일단 임시
        legendaryDustSlot = CreateSlot(legendaryDustIcon, StageManager.data.Gold); // 일단 임시
    }

    private CurrencySlotUI CreateSlot(Sprite icon, int initialAmount)
    {
        GameObject slotObj = Instantiate(currencySlotPrefab, transform);
        CurrencySlotUI slotUI = slotObj.GetComponent<CurrencySlotUI>();
        slotUI.SetData(icon, initialAmount);
        return slotUI;
    }

    // --- 재화 업데이트 메서드 ---
    private void UpdateGold(int amount) => goldSlot.UpdateAmount(amount);
    private void UpdateSoulCoin(int amount) => soulCoinSlot.UpdateAmount(amount);
    private void UpdateLegendaryDust(int amount) => legendaryDustSlot.UpdateAmount(amount);
}
