using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class CardPanel : MonoBehaviour
{
    [SerializeField] Image cardImg;
    [SerializeField] TMP_Text cardName;
    [SerializeField] TMP_Text cardDescription;


    public void UpdateUI(StructureSO structure)
    {
        // 카드 이미지 로딩 후 적용해주기
        //        cardImg.sprite = ResourceManager.Instance.Load<Sprite>(structure.SpriteID);
        // 카드 이름 적용해주기
        cardName.text = structure.CardName;
        // 카드 설명 적용해주기
        cardDescription.text = structure.CardDesc;

    }
}
