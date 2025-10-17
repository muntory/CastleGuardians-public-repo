using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public class CardListEntry
{
    public string key;
    public List<GameObject> value;
}

public class GameManager : Singleton<GameManager>
{
    public PlayerStatus Player;

    public Dictionary<string, List<GameObject>> cardList = new Dictionary<string, List<GameObject>>();
    public Dictionary<int, int> cardNumber = new();

    [Header("Inspector에서 보기용")]
    public List<CardListEntry> cardListInspector = new();

    private void Awake()
    {
        // Dictionary 초기화
        cardList = new Dictionary<string, List<GameObject>>()
        {
            { "L", new List<GameObject>() },
            { "E", new List<GameObject>() },
            { "R", new List<GameObject>() },
            { "C", new List<GameObject>() }
        };

        // 인스펙터용 리스트로 복사
        SyncCardListToInspector();
    }

    public void SyncCardListToInspector()
    {
        cardListInspector = cardList
            .Select(kv => new CardListEntry { key = kv.Key, value = kv.Value })
            .ToList();
    }


    public void GameStart()
    {
       
    }

    private void Start()
    {
        UIManager.Instance.OpenUI<GameplayUI>();
    }
/*
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha0))
        {
            Time.timeScale = 5.0f;
        }
        if (Input.GetKeyDown(KeyCode.Alpha9))
        {
            Time.timeScale = 1.0f;
        }
    }*/
}
