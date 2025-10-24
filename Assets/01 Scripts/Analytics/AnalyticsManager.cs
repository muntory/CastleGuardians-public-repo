using System.Collections;
using System.Collections.Generic;
using Unity.Services.Analytics;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services;
using UnityEngine;
using System.Text;

public class AnalyticsManager : Singleton<AnalyticsManager>
{
    // Start is called before the first frame update
    async void Start()
    {
        await UnityServices.InitializeAsync();

        if (!AuthenticationService.Instance.IsSignedIn)
            await AuthenticationService.Instance.SignInAnonymouslyAsync();

        Debug.Log($"Player ID: {AuthenticationService.Instance.PlayerId}");

        AnalyticsService.Instance.StartDataCollection();
    }

    private void OnApplicationQuit()
    {
        AnalyticsService.Instance.Flush();
        AnalyticsService.Instance.StopDataCollection();
    }

    public void StageTry(int stageN, int retryN)
    {
        var customEvent = new CustomEvent("stage_try")
        {
            { "stageNumber", stageN },
            { "retryCount", retryN },
        };


        AnalyticsService.Instance.RecordEvent(customEvent);
        AnalyticsService.Instance.Flush();


        Debug.Log($"Analytics Event Sent: stage_number={stageN}, retry={retryN}");
    }

    public void StageEndFlag(int stageN, bool isClear, float playTime)
    {
        var customEvent = new CustomEvent("stage_end")
        {
            { "stageNumber", stageN },
            { "isClear", isClear },
            { "playTime", playTime },
        };

        AnalyticsService.Instance.RecordEvent(customEvent);
        AnalyticsService.Instance.Flush();


    }

    public void TryCardDraw(int crawCount, int totalDraw, int stageN, int retryN)
    {
        var customEvent = new CustomEvent("card_draw")
        {
            { "stageNumber", stageN },
            { "drawCount", totalDraw },
            { "retryCount", retryN },
            { "drawCount", crawCount },
        };
        AnalyticsService.Instance.RecordEvent(customEvent);
        AnalyticsService.Instance.Flush();

    }

    public void DrawEpic(int totalDraw, int stageN, string ID)
    {
        var customEvent = new CustomEvent("epic_draw")
        {
            { "stageNumber", stageN },
            { "drawCount", totalDraw },
            { "dataID", ID },
        };
        AnalyticsService.Instance.RecordEvent(customEvent);
        AnalyticsService.Instance.Flush();

    }

    public void CardChange(int stageN, int retryN, string ID)
    {
        var customEvent = new CustomEvent("card_change")
        {
            { "stageNumber", stageN },
            { "retryCount", retryN },
            { "dataID", ID },
        };
        AnalyticsService.Instance.RecordEvent(customEvent);
        AnalyticsService.Instance.Flush();

    }

    public void CardFusion(int totalDraw, List<string> ids, int grade, string resultID)
    {
        StringBuilder str = new();
        foreach(var id in ids)
        {
            str.Append(id);
            str.Append(',');
        }

        var customEvent = new CustomEvent("card_change")
        {
            { "drawCount", totalDraw },
            { "fusionSources", str.ToString() },
            { "grade", grade },
            { "resultID" , resultID },
        };
        AnalyticsService.Instance.RecordEvent(customEvent);
        AnalyticsService.Instance.Flush();

    }
}
