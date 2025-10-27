using UnityEngine;

public class BaseWeaponSO : ScriptableObject
{
    [Header("카드 등급")]
    public CardGrade cardGrade = CardGrade.Common;

    [Header("SO Number")]
    public int soNumber;

    [Header("Base Data")]
    public string Name;
    public string Desciption;
    // 무기 설명
    // 아이콘 등 추가 가능

    [Header("Weapon Data")]
    public float Damage;
    public float ScanRange;         // 공격 범위(반지름)
    public float AttackCooldown;    // 공격 주기
    public WeaponType Type;
    public AudioClip SoundEffect;

    [Header("업그레이드 정보")]
    public int upgradeDataID;

    public CardGrade GetRank()
    {
        return cardGrade;
    }
}


public enum WeaponType
{
    Ranged, Melee
}