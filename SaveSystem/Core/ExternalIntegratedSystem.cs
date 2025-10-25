using System;
using Cysharp.Threading.Tasks;
using NetworkConnector;
using UnityEngine;

#if UNITY_ANDROID
using Projects.DataManagement.Data.Cloud.SaveSystem.AOS;
#endif

namespace Projects.DataManagement.Data.Cloud.SaveSystem.Core
{
    public class ExternalIntegratedSystem
    {
        #region Fields
    
        public const string DataFileName = "playerData.dat";
        public static bool IsComplete { get; private set; }
        public static AbstractServices CrossPlatformService;
        public static event Action OnAuthenticateSuccess;
        public static event Action OnAuthenticateFailed;
        public static event Action OnSavedSuccess;
        public static event Action OnSavedFailed;
        public static event Action OnLoadedSuccess;
        public static event Action OnLoadedFailed;
        #endregion

        public void Initialize()
        {
#if UNITY_ANDROID
            CrossPlatformService = new GooglePlayGameServices();
#elif UNITY_IOS
            CrossPlatformService = new GameCenterServices();
#endif
            CrossPlatformService.Initialize();
            CrossPlatformService.Authenticate();
        }

        #region Save & Load

        public static void LoadDataFromLocal()
        {
            InGameDB.Instance.LoadLocalData();
            IsComplete = true;
            OnLoadedSuccess?.Invoke();
        }

        public static void LoadResult(bool result)
        {
            if (result) OnLoadedSuccess?.Invoke();
            else OnLoadedFailed?.Invoke();
        }

        public static void AuthResult(bool isAuthenticated)
        {
            if (isAuthenticated) OnAuthenticateSuccess?.Invoke();
            else OnAuthenticateFailed?.Invoke();
        }

        public static void SaveResult(bool isSaveResult)
        {
            if (isSaveResult) OnSavedSuccess?.Invoke();
            else OnSavedFailed?.Invoke();
        }

        public static void SaveData()
        {
            SaveLocal().Forget();
            SaveServer().Forget();
        }

        private static async UniTaskVoid SaveLocal()
        {
            try
            {
                InGameDB.Data.LastExitTime = DateTime.Now.ToString("O");
                InGameDB.Instance.SaveLocalData();
                Debug.Log("로컬 데이터 저장 완료");
            }
            catch (Exception ex)
            {
                Debug.LogError($"로컬 데이터 저장 실패: {ex.Message}");
            }
        }

        private static async UniTaskVoid SaveServer()
        {
            try
            {
                if (!NConnector.IsConnected) return;
                if (CrossPlatformService == null) return;
            
                if (CrossPlatformService.IsAuthenticated())
                {
                    CrossPlatformService.SaveDataBackground();
                    Debug.Log("서버 데이터 저장 완료");
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"서버 데이터 저장 실패: {ex.Message}");
            }
        }
        #endregion
    }
}