using System.Collections;
using UnityEngine;

public class CardList : MonoBehaviour
{
    private CardMenuUI cardList;
    private void Start()
    {
        cardList = GetComponent<CardMenuUI>();
        CardSetting();
    }

    private void CardSetting()
    {
        StartCoroutine(InitializeCardPools());
    }
    
    private IEnumerator InitializeCardPools()
    {
        yield return null;

        InputSODataStructure("WallSO", 340000);
        InputSODataStructure("BarrackSO", 330000);
        InputSODataStructure("BarrackSO", 330001);
        InputSODataStructure("TowerSO", 320000);
        InputSODataStructure("GoldMiningSO", 310000);
        InputSODataStructure("BasementSO", 300000);
        InputSODataStructure("BasementSO", 300001);
        InputSODataStructure("BasementSO", 300002);
        InputSODataStructure("BasementSO", 301000);
        InputSODataStructure("BasementSO", 302000);
        InputSODataStructure("BasementSO", 303000);

        yield return null;

        // 무기
        //            InputSODataWeapon(cardName, grade, "Bow", 560001);
        //            InputSODataWeapon(cardName, grade, "Sword", 550002);

        yield return null;

        //카드 반납
        //foreach (Transform child in cardContentParent)
        //    ObjectPoolManager.Instance.ResivePool(child.name, child.gameObject, cardContentParent);
    }

    //카드 데이터 집어넣고 생성 건물쪽
    private void InputSODataStructure(string classname, int sonumber)
    {
        StructureSO so = classname switch
        {
            "WallSO" => Instantiate(DataManager.Instance.GetSOData<WallSO>(sonumber)),
            "GoldMiningSO" => Instantiate(DataManager.Instance.GetSOData<GoldMiningSO>(sonumber)),
            "TowerSO" => Instantiate(DataManager.Instance.GetSOData<TowerSO>(sonumber)),
            "BarrackSO" => Instantiate(DataManager.Instance.GetSOData<BarrackSO>(sonumber)),
            "BasementSO" => Instantiate(DataManager.Instance.GetSOData<BasementSO>(sonumber)),
            _ => null
        };
        so.name = so.name.Replace("(Clone)", "");
        cardList.cardDatas.Add(so);

        /*
        string cardName = $"{so.cardGrade.ToString()[0]}_Card";

        if (!ObjectPoolManager.Instance.ContainsPool(cardName, cardContentParent))
            ObjectPoolManager.Instance.CreatePool(cardName, cardContentParent);

        GameObject cardObj = ObjectPoolManager.Instance.GetPool(cardName, cardContentParent);
        CardData cardData = cardObj.GetComponent<CardData>();

        cardData.soNumber = so.soNumber;
        cardData.cardScriptableObject = so;
        */
    }

    private void InputSODataWeapon( string weaponname, int sonumber)
    {
        BaseWeaponSO so = weaponname switch
        {
            "Bow" => Instantiate(DataManager.Instance.GetSOData<RangedWeaponSO>(sonumber)),
            "Sword" => Instantiate(DataManager.Instance.GetSOData<MeleeWeaponSO>(sonumber)),
            _ => null
        };

        so.name = so.name.Replace("(Clone)", "");

        cardList.cardDatas.Add(so);

        /* 
        string cardName = $"{so.cardGrade.ToString()[0]}_Card";

        if (!ObjectPoolManager.Instance.ContainsPool(cardName, cardContentParent))
            ObjectPoolManager.Instance.CreatePool(cardName, cardContentParent);

        GameObject cardObj = ObjectPoolManager.Instance.GetPool(cardName, cardContentParent);
        CardData cardData = cardObj.GetComponent<CardData>();

        cardData.soNumber = so.soNumber;
        cardData.cardScriptableObject = so;
        */
    }

}
