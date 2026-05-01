using System;
using System.Web;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using EMSRMS.Models;

namespace EMSRMS.Repositories
{
    public class MaintenanceRepository : IMaintenanceRepository
    {
        private MaintenanceContext _context;

        public MaintenanceRepository(MaintenanceContext context)
        {
            this._context = context;
        }

        public IEnumerable<MaintenanceRequest> GetAll()
        {
            return _context.MaintenanceRequests.ToList();
        }

        public MaintenanceRequest GetById(int id)
        {
            return _context.MaintenanceRequests.Find(id);
        }

        public void Insert(MaintenanceRequest request)
        {
            _context.MaintenanceRequests.Add(request);
        }

        public void Update(MaintenanceRequest request)
        {
            _context.Entry(request).State = EntityState.Modified;
        }

        public void Delete(int id)
        {
            MaintenanceRequest request = _context.MaintenanceRequests.Find(id);
            _context.MaintenanceRequests.Remove(request);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}