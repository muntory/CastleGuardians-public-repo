using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    public PlayerStatus Player;

    //public Dictionary<string, List<GameObject>> cardList = new Dictionary<string, List<GameObject>>();
    public Dictionary<string, List<ScriptableObject>> cardList = new ()
        {
            { "L", new () },
            { "E", new () },
            { "R", new () },
            { "C", new () }
        };
    public Dictionary<int, int> cardNumber = new();

    public List<ScriptableObject> lCard = new();
    public List<ScriptableObject> eCard = new();
    public List<ScriptableObject> rCard = new();
    public List<ScriptableObject> cCard = new();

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
