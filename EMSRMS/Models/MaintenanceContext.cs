using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace EMSRMS.Models
{
    public class MaintenanceContext : DbContext
    {
        // "DefaultConnection" matches the name in your Web.config file
        public MaintenanceContext() : base("DefaultConnection") { }

        public DbSet<MaintenanceRequest> MaintenanceRequests { get; set; }
    }
}