using EMS.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMS.Repositories.Inerfaces
{
    public interface IAdminRepo
    {
        IEnumerable<Employee> GetAll();

        IEnumerable<LeaveApplication> GetAllApplication();

        LeaveApplication GetById(int appId);

        void UpdateApplication(int appId, string status);
    }
}
