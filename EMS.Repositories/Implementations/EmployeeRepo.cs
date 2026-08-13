using EMS.Entities;
using EMS.Repositories.Inerfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMS.Repositories.Implementations
{
    public class EmployeeRepo : IEmployeeRepo
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<LeaveApplication> GetApplications(int empId)
        {
            var leavapps = _context.LeaveApplications.Where(x=>x.EmployeeId == empId).ToList();
            return leavapps;
        }

        public Employee GetById(int id)
        {
            return _context.Employees.Find(id);
        }

        public Employee GetUserInfo(string email, string password)
        {
            var user = _context.Employees.
                FirstOrDefault
                (x=>x.Email==email 
                && x.Password==password);
            return user;
        }

        public void RegisterEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
        }

        public void SubmitApplication(LeaveApplication leaveApplication)
        {
            _context.LeaveApplications.Add(leaveApplication);
            _context.SaveChanges();    
        }

        public void UpdateEmployee(Employee employee)
        {
            _context.Employees.Update(employee);
            _context.SaveChanges();
        }
    }
}
