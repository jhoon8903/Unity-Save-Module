
namespace Projects.DataManagement.Data.Cloud.SaveSystem.Core
{
    public interface IServices
    {
        void Initialize();
        bool IsAuthenticated();
        void Authenticate();
        void SaveData();
        void LoadData();
    }
}