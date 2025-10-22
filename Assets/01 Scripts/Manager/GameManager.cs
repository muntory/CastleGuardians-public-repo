using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;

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

//    [Header("Inspector에서 보기용")]
//    public List<CardListEntry> cardListInspector = new();

    private void Awake()
    {


        // 인스펙터용 리스트로 복사
        SyncCardListToInspector();
    }

    public void SyncCardListToInspector()
    {
/*        cardListInspector = cardList
            .Select(kv => new CardListEntry { key = kv.Key, value = kv.Value })
            .ToList();*/
    }


    [Header("소지 카드 확인용")]
    public List<ScriptableObject> lCard = new();
    public List<ScriptableObject> eCard = new();
    public List<ScriptableObject> rCard = new();
    public List<ScriptableObject> cCard = new();

    [Header("모든카드 SO Data")]
    public List<ScriptableObject> cardDatas = new();


    public void GameStart()
    {
       
    }

    private void Start()
    {
        UIManager.Instance.OpenUI<GameplayUI>();
        
        //so라벨화 로드
        StartCoroutine(SODataLoad("cardSO", true));

        //처음 가지고 있는 카드 세팅 해야함
        //StartCoroutine(SODataLoad("startCardSO", true));
    }

    private void CardSetting()
    {
        StartCoroutine(InitializeCardPools());
    }

    private void StartCardSetting(int soNumber)
    {
        StageManager.data.cardInventory[soNumber] = new();
        StageManager.data.cardInventory[soNumber]++;
    }

    private IEnumerator InitializeCardPools()
    {
        yield return null;

        //InputSODataStructure("WallSO", 340000);
        //InputSODataStructure("BarrackSO", 330000);
        //InputSODataStructure("BarrackSO", 330001);
        //InputSODataStructure("TowerSO", 320000);
        //InputSODataStructure("GoldMiningSO", 310000);
        //InputSODataStructure("BasementSO", 300000);
        //InputSODataStructure("BasementSO", 300001);
        //InputSODataStructure("BasementSO", 300002);
        //InputSODataStructure("BasementSO", 301000);
        //InputSODataStructure("BasementSO", 302000);
        //InputSODataStructure("BasementSO", 303000);

        yield return null;

        // 무기
        //            InputSODataWeapon(cardName, grade, "Bow", 560001);
        //            InputSODataWeapon(cardName, grade, "Sword", 550002);

        yield return null;

        //카드 반납
        //foreach (Transform child in cardContentParent)
        //    ObjectPoolManager.Instance.ResivePool(child.name, child.gameObject, cardContentParent);
    }

    public void Update()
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
            foreach (var d in data.structureCards.Keys)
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
        cardDatas.Add(so);
    }

    private void InputSODataWeapon(string weaponname, int sonumber)
    {
        BaseWeaponSO so = weaponname switch
        {
            "Bow" => Instantiate(DataManager.Instance.GetSOData<RangedWeaponSO>(sonumber)),
            "Sword" => Instantiate(DataManager.Instance.GetSOData<MeleeWeaponSO>(sonumber)),
            _ => null
        };

        so.name = so.name.Replace("(Clone)", "");

        cardDatas.Add(so);
    }

    private IEnumerator SODataLoad(string label,bool addData)
    {
        bool isDone = false;
        List<ScriptableObject> loadedList = null;

        DataManager.Instance.LoadSODataByLabel<ScriptableObject>(label, (list) =>
        {
            loadedList = new List<ScriptableObject>(list);
            isDone = true;
        });

        yield return new WaitUntil(() => isDone);

        
        foreach (ScriptableObject data in loadedList)
        {
            if (data is StructureSO structure)
                if (addData)
                    cardDatas.Add(structure);
                else
                    StartCardSetting(structure.soNumber);
            else if (data is BaseWeaponSO weapon)
                if(addData)
                    cardDatas.Add(weapon);
                else
                    StartCardSetting(weapon.soNumber);

            yield return null; 
        }

    }
}
