using EMS.Entities;
using EMS.Repositories.Inerfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMS.Repositories.Implementations
{
    public class AdminRepo : IAdminRepo
    {
        private readonly ApplicationDbContext _context;

        public AdminRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Employee> GetAll()
        {
            return _context.Employees.ToList();
        }

        public IEnumerable<LeaveApplication> GetAllApplication()
        {
            return _context.LeaveApplications.Include(x=>x.Employee).ToList(); 
        }

        public LeaveApplication GetById(int appId)
        {
            return _context.LeaveApplications.
                Include(x=>x.Employee).
                FirstOrDefault(x=>x.Id==appId);
        }

        public void UpdateApplication(int appId, string status)
        {
            var apptoUpdate = _context.LeaveApplications.Find(appId);
            apptoUpdate.Status= status;
            _context.SaveChanges();
        }
    }
}
