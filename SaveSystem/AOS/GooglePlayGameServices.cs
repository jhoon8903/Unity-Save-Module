#if UNITY_ANDROID
using System;
using System.Text;
using GooglePlayGames;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.SavedGame;
using Newtonsoft.Json;
using Projects.DataManagement.Data.Cloud.SaveSystem.Core;
using Projects.DataManagement.Structure;
using UnityEngine;

namespace Projects.DataManagement.Data.Cloud.SaveSystem.AOS
{
    public class GooglePlayGameServices : AbstractServices, IServices
    {
        #region Fields

        private ISavedGameMetadata _cachedGameMetadata;
        private ISavedGameClient _cachedGameClient;
        private SavedGameMetadataUpdate _updateBuilder;

        #endregion
    
        #region Initialize & Authenticate

        public override void Initialize()
        {
            PlayGamesPlatform.DebugLogEnabled = IsDebug;
            PlayGamesPlatform.Activate();
        }

        public override bool IsAuthenticated() => PlayGamesPlatform.Instance.IsAuthenticated();

        public override void Authenticate()
        {
            PlayGamesPlatform.Instance.Authenticate(ProcessAuthenticate);
        }

        protected override void ProcessAuthenticate(SignInStatus signInStatus)
        {
            Log($"[GPGS] auth : {signInStatus.ToString()}");
            try
            {
                if (signInStatus == SignInStatus.Success)
                {
                    Log($"[GPGS Auth Success] player name : {Social.localUser.userName}");
                    try
                    {
                        ExternalIntegratedSystem.AuthResult(true);
                    }
                    catch (Exception e)
                    {
                        LogError($"[GPGS Auth Failed] : {e.Message}");
                        ExternalIntegratedSystem.AuthResult(false);
                    }
                }
                else
                {
                    LogError($"[GPGS Auth Failed]");
                    ExternalIntegratedSystem.AuthResult(false);
                }
            }
            catch (Exception e)
            {
                LogError($"[GPGS Auth Failed] : {e.Message}");
                ExternalIntegratedSystem.AuthResult(false);
            }
        
        }

        private void OpenGameDataInternal()
        {
            if (PlayGamesPlatform.Instance == null) return;
            _cachedGameClient = PlayGamesPlatform.Instance.SavedGame;
            _cachedGameClient.OpenWithAutomaticConflictResolution(ExternalIntegratedSystem.DataFileName
                , DataSource.ReadCacheOrNetwork
                , ConflictResolutionStrategy.UseLastKnownGood
                , (savedGameRequestStatus, savedGameMetadata) =>
                {
                    if (savedGameRequestStatus == SavedGameRequestStatus.Success)
                    {
                        _updateBuilder = new SavedGameMetadataUpdate.Builder().Build();
                        _cachedGameMetadata = savedGameMetadata;
                        Log($"[GPGS] Success Open");
                    }
                    else
                    {
                        LogError($"[GPGS] Failed Open");
                    }
                });
        }
    
        #endregion
    
        #region Saved


        private void OpenCacheSave()
        {
            try
            {
                if (PlayGamesPlatform.Instance == null) return;
                _cachedGameClient = PlayGamesPlatform.Instance.SavedGame;
                _cachedGameClient.OpenWithAutomaticConflictResolution(ExternalIntegratedSystem.DataFileName
                    , DataSource.ReadCacheOrNetwork
                    , ConflictResolutionStrategy.UseLastKnownGood
                    , (savedGameRequestStatus, savedGameMetadata) =>
                    {
                        if (savedGameRequestStatus == SavedGameRequestStatus.Success)
                        {
                            _updateBuilder = new SavedGameMetadataUpdate.Builder().Build();
                            _cachedGameMetadata = savedGameMetadata;
                            Log($"[GPGS] Success Open");
                            SaveDataBackground();
                        }
                        else
                        {
                            LogError($"[GPGS] Failed Open");
                        }
                    });
            }
            catch (Exception e)
            {
                LogError($"[GPGS] Failed Exception : {e}");
            }
        
        }
        public override void SaveData()
        {
            OpenSaveGame();
        }

        public override void SaveDataBackground()
        {
            if (_cachedGameMetadata != null)
            {
                if (!_cachedGameMetadata.IsOpen)
                {
                    LogError("[GPGS] CachedGameMetaData is not open.");
                    return;
                }
        
                var jsonData = JsonConvert.SerializeObject(InGameDB.Data);
                var byteData = Encoding.UTF8.GetBytes(jsonData);
                _cachedGameClient.CommitUpdate(_cachedGameMetadata, _updateBuilder, byteData, OnSavedGameWritten);
                ExternalIntegratedSystem.SaveResult(true);
                Log($"[GPGS Background Saved Data] : {jsonData}");
            }
            else
            {
                OpenCacheSave();
            }
        }

        private void OpenSaveGame()
        {
            ISavedGameClient savedGameClient = PlayGamesPlatform.Instance.SavedGame;
            savedGameClient.OpenWithAutomaticConflictResolution(ExternalIntegratedSystem.DataFileName
                , DataSource.ReadCacheOrNetwork
                , ConflictResolutionStrategy.UseLastKnownGood
                , OnSavedGameOpened);
        }

        private void OnSavedGameOpened(SavedGameRequestStatus gameRequestStatus, ISavedGameMetadata gameMetadata)
        {
            ISavedGameClient savedGameClient = PlayGamesPlatform.Instance.SavedGame;

            if (gameRequestStatus == SavedGameRequestStatus.Success)
            {
                SavedGameMetadataUpdate updateBuilder = new SavedGameMetadataUpdate.Builder().Build();
                string jsonData = JsonConvert.SerializeObject(InGameDB.Data);
                byte[] byteData = Encoding.UTF8.GetBytes(jsonData);
            
                savedGameClient.CommitUpdate(gameMetadata, updateBuilder, byteData, OnSavedGameWritten);
                ExternalIntegratedSystem.SaveResult(true);
                Log($"[GPGS Saved Data] : {jsonData}");
            }
            else
            {
                ExternalIntegratedSystem.SaveResult(false);
                LogError("[GPGS Save Failed!]");
            }
        }

        private void OnSavedGameWritten(SavedGameRequestStatus gameRequestStatus, ISavedGameMetadata gameMetadata)
        {
            if (gameRequestStatus == SavedGameRequestStatus.Success)
            {
                Log("[GPGS Saved Write complete]");
                OpenGameDataInternal();
            }
            else
            {
                LogError("[GPGS Saved Write Failed!]");
            }
        }

        #endregion
    
        #region Loaded

        public override void LoadData()
        {
            OpenLoadGame();
        }
    
        private void OpenLoadGame()
        {
            ISavedGameClient savedGameClient = PlayGamesPlatform.Instance.SavedGame;
            savedGameClient.OpenWithAutomaticConflictResolution(ExternalIntegratedSystem.DataFileName
                , DataSource.ReadCacheOrNetwork
                , ConflictResolutionStrategy.UseLastKnownGood
                , OnLoadedGameData);
        }

        private void OnLoadedGameData(SavedGameRequestStatus gameRequestStatus, ISavedGameMetadata gameMetadata)
        {
            ISavedGameClient savedGameClient = PlayGamesPlatform.Instance.SavedGame;

            if (gameRequestStatus == SavedGameRequestStatus.Success)
            {
                Log("[GPGS Loaded Complete]");
                try
                {
                    savedGameClient.ReadBinaryData(gameMetadata, OnSavedGameDataLoad);
                }
                catch (Exception e)
                {
                    LogError($"[GPGS Load Failed!] : {e.Message}");
                    ExternalIntegratedSystem.LoadResult(false);
                }
            }
            else
            {
                LogError("[GPGS Load Failed!]");
                ExternalIntegratedSystem.LoadResult(false);
            }
        }

        private void OnSavedGameDataLoad(SavedGameRequestStatus gameRequestStatus, byte[] loadedData)
        {
            string stringData = Encoding.UTF8.GetString(loadedData);
        
            // 서비스 연동이 처음 되었을 때 (기존, 신규 유저 다 포함)
            if (string.IsNullOrEmpty(stringData))
            {
                Log("[GPGS] : No data. Save 'init data' or 'local data'");
                DataLoadToFirstServices();
            }
            // 서비스 연동이 이미 되어 있는 상태일 경우
            else
            {
                try
                {
                    var gpgsPlayerData = JsonConvert.DeserializeObject<PlayerData>(stringData);
                    DataLoadToAlready(gpgsPlayerData);
                    Log($"[GPGS] Loaded Data : {JsonConvert.SerializeObject(InGameDB.Data)}");
                }
                catch (Exception e)
                {
                    LogError($"[GPGS Load Failed!] : {e.Message}");
                    DataLoadToAlready(InGameDB.Data);
                }
            }
            ExternalIntegratedSystem.LoadResult(true);
        }

        #endregion
    }
}
#endif