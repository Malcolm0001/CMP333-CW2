using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using EMSRMS.Models;

namespace EMSRMS.Repositories
{
    public interface IMaintenanceRepository
    {
        // Get all maintenance requests to show in a list
        IEnumerable<MaintenanceRequest> GetAll();

        // Find one specific request by its ID
        MaintenanceRequest GetById(int id);

        // Add a new request to the system
        void Insert(MaintenanceRequest request);

        // Update an existing request
        void Update(MaintenanceRequest request);

        // Remove a request from the system
        void Delete(int id);

        // Save changes to the database
        void Save();
    }
}