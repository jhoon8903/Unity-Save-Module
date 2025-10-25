
#if UNITY_IOS
using System;
using Newtonsoft.Json;
using Projects.DataManagement.Data;
using Projects.DataManagement.Data.Cloud.SaveSystem.Core;
using Projects.DataManagement.Structure;
using UnityEngine;

public class GameCenterServices : AbstractServices, IServices
{
#region Initialize & Authenticate

    public override void Initialize()
    {
        
    }

    public override bool IsAuthenticated() => Social.localUser.authenticated;

    public override void Authenticate() => ProcessAuthenticate();

    protected override void ProcessAuthenticate()
    {
#if UNITY_EDITOR
        ExternalIntegratedSystem.AuthResult(false);
        return;
#endif
        try
        {

            if (!IsAuthenticated())
            {
                Social.localUser.Authenticate(success =>
                {
                    if (success)
                    {
                        Log($"[iOS GC Auth Success] player name : {Social.localUser.userName}");
                        ExternalIntegratedSystem.AuthResult(true);
                    }
                    else
                    {
                        LogError($"[iOS GC Auth Failed");
                        ExternalIntegratedSystem.AuthResult(false);
                    }
                });
            }
            else
            {
                Log($"[iOS GC Auth Success] player name : {Social.localUser.userName}");
                ExternalIntegratedSystem.AuthResult(true);
            }
        }
        catch
        {
            ExternalIntegratedSystem.AuthResult(false);
        }
    }

#endregion

#region Saved

    public override void SaveData()
    {
        try
        {
            InGameDB.Data.LastExitTime = DateTime.UtcNow.ToString("O");
            string jsonData = JsonConvert.SerializeObject(InGameDB.Data);
            NativeCloudSaveWrapper.SaveJson(ExternalIntegratedSystem.DataFileName, jsonData);
            Log($"[IOS GC] Saved Success");
            ExternalIntegratedSystem.SaveResult(true);
        }
        catch (Exception exception)
        {
            LogError($"[iOS GC] Can't saved EXCEPTION : {exception.Message}");
            ExternalIntegratedSystem.SaveResult(false);
        }
    }

    public override void SaveDataBackground()
    {
        SaveData();
    }

#endregion

#region Loaded

    public override void LoadData()
    {
        try
        {
            #if !UNITY_EDITOR
            string playerDataJson = NativeCloudSaveWrapper.LoadJson(ExternalIntegratedSystem.DataFileName);
            LoadDataProcess(playerDataJson);
            ExternalIntegratedSystem.LoadResult(true);
            #else
            ExternalIntegratedSystem.LoadDataFromLocal();
            #endif
            Log($"[IOS GC] Loaded Complete : {InGameDB.Data}");
        }
        catch (Exception exception)
        {
            LogError($"[iOS GC] Can't loaded EXCEPTION : {exception.Message}");
            ExternalIntegratedSystem.LoadResult(false);
        }
    }

    private void LoadDataProcess(string loadedData)
    {
        if (string.IsNullOrEmpty(loadedData))
        {
            Log("[iOS GC] : No data. Save 'init data' or 'local Data'");
            DataLoadToFirstServices();
        }
        else
        {
            Log($"[iOS GC] Loaded Data : {loadedData}");
            PlayerData servicePlayerData = JsonConvert.DeserializeObject<PlayerData>(loadedData);
            DataLoadToAlready(servicePlayerData);
        }
    }

#endregion
}
#endif