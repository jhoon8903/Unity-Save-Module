using System;
using Projects.DataManagement.Data.Modular.Player;
using Projects.DataManagement.Structure;
using UnityEngine;
#if UNITY_ANDROID
using GooglePlayGames.BasicApi;
#endif

namespace Projects.DataManagement.Data.Cloud.SaveSystem.Core
{
    public abstract class AbstractServices : IServices
    {
        #region Fields

        protected const bool IsDebug = true;

        #endregion
    
        #region Virtual & Abstract

#if UNITY_ANDROID
        protected abstract void ProcessAuthenticate(SignInStatus signInStatus);
#elif UNITY_IOS
        protected abstract void ProcessAuthenticate();
#endif

        public abstract void Initialize();
        public abstract bool IsAuthenticated();
        public abstract void Authenticate();
        public abstract void SaveData();
        public abstract void SaveDataBackground();
        public abstract void LoadData();

        #endregion
    
        #region Load Mecahnism

        /// <summary>
        /// 서비스 연동(GPGS, GameCenter)이 처음 되었을 때
        /// 신규/기존 유저 전부 포함 (로컬 데이터를 기준으로 가져옴)
        /// </summary>
        protected void DataLoadToFirstServices()
        {
            // ID Setup or Overwrite
            LoadToLocalDataAndServiceSaveProcess();
            InGameDB.Data.ID = Social.localUser.id;
        }

        protected void DataLoadToAlready(PlayerData servicePlayerData)
        {
            PlayerData localPlayerData = InGameDB.Instance.LoadLocalData();
        
            // Local Exit Time이 없을 경우 무조건 서비스 데이터를 사용
            if (string.IsNullOrEmpty(localPlayerData.LastExitTime))
            {
                Log("DATA FIRST LOAD");
                InGameDB.Data = servicePlayerData;
                return;
            }
            // 로컬 데이터가 최신본일 경우 갱신 및 오버라이트
            if (IsLocalDataCompareLatest(localPlayerData, servicePlayerData))
            {
                Log("DATA EXIST - FEATURE SERVER");
                InGameDB.Data = servicePlayerData;
            }
            // ServiceData가 최신본일경우
            else
            {
                Log("DATA EXIST - FEATURE LOCAL ");
                InGameDB.Data = localPlayerData;
                InGameDB.Data.ID = Social.localUser.id;
                SaveData();
            }
        }

        private bool IsLocalDataCompareLatest(PlayerData localPlayerData, PlayerData servicePlayerData)
        {
            try
            {
                if (DateTime.TryParse(localPlayerData.LastExitTime, out DateTime localLastExitTime) &&
                    DateTime.TryParse(servicePlayerData.LastExitTime, out DateTime serviceLastExitTime))
                {
                    return localLastExitTime < serviceLastExitTime;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        private void LoadToLocalDataAndServiceSaveProcess()
        {
            InGameDB.Instance.LoadLocalData();
            SaveData();
        }

        #endregion
    
        #region Utils

        protected void Log(string message)
        {
            if (IsDebug)
            {
                Debug.Log(message);
            }
        }

        protected void LogWarning(string message)
        {
            if (IsDebug)
            {
                Debug.LogWarning(message);
            }
        }
    
        protected void LogError(string message)
        {
            if (IsDebug)
            {
                Debug.LogError(message);
            }
        }

        #endregion
    }
}