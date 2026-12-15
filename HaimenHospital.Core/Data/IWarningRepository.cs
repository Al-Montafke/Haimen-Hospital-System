using HaimenHospital.Core.Models;

namespace HaimenHospital.Core.Data
{
    public interface IWarningRepository
    {
        List<UserWarning> GetAll();   // newest first
        void Add(UserWarning warning);
    }
}
