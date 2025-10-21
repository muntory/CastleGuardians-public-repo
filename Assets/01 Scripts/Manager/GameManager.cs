using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System.IO;
using System;

[System.Serializable]
public class CardListEntry
{
    public string key;
    public List<GameObject> value;
}

public class GameManager : Singleton<GameManager>
{
    public PlayerStatus Player;

    //public Dictionary<string, List<GameObject>> cardList = new Dictionary<string, List<GameObject>>();
    public Dictionary<string, List<ScriptableObject>> cardList { get; set; }
        = new ()
        {
            { "L", new () },
            { "E", new () },
            { "R", new () },
            { "C", new () }
        };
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

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha0))
        {
            GameSave();
        }
        if (Input.GetKeyDown(KeyCode.Alpha9))
        {
            GameLoad();
            StageManager.Instance.GetGold(0);
        }
    }

    public void GameSave()
    {
        var data = JsonConvert.SerializeObject(StageManager.data);
        Debug.Log(data);

        string path = string.Concat(Application.persistentDataPath, "/save.dat");

        CryptoManager crypt = new();
        var encrypted = crypt.EncryptString(data);


        File.WriteAllText(path, encrypted);
    }

    public void GameLoad()
    {
        string path = string.Concat(Application.persistentDataPath, "/save.dat");

        if (!File.Exists(path))
        {
            Debug.Log("There is no save data");
            return;
        }

        string encryptedData = File.ReadAllText(path);

        CryptoManager crypt = new();

        string json = crypt.DecryptString(encryptedData);

        Debug.Log(json);

        try
        {
            var data = JsonConvert.DeserializeObject<GameData>(json);
            Debug.Log(data.structureCards.Count);
            foreach(var d in data.structureCards.Keys)
            {
                Debug.Log(d);
            }
            StageManager.data = data;
            StageManager.Instance.Stage.seedController.LoadStructure();
        }
        catch (Exception e)
        {
            Debug.LogError($"Load Game Data Fail. Error : {e.Message} exception!");
        }
    }
}
