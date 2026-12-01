using SmartWorkSpaseADL.Entities;
using SmartWorkSpaseADL.Entities.DAL.Entities;
using SmartWorkSpasePLL.Services.Classes;
using SmartWorkSpasePLL.Utilise;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartWorkSpasePLL.Services.Interfaces
{
    public interface IfineService
    {
        Task<List<Fine>> GetAllFine(string userid);


        Task<Fine> GetAllFineByid(string userid, int id);

        Task<bool> AddFine(string userid);

        Task<bool> PaidFine(string userid);

        Task<Notification> CheckFineWarning(string userid);


    }
}
