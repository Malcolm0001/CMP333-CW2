using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace EMSRMS.Models
{
    public class MaintenanceRequest
    {
        [Key]
        public int ID { get; set; }

        [Required, Display(Name = "Equipment Name")]
        public string EquipmentName { get; set; } // e.g., "HVAC Unit – Block B"

        [Required]
        public string AssetID { get; set; } // e.g., EQP-78452

        public string Location { get; set; } // e.g., Engineering Building

        [Required]
        public string FaultDescription { get; set; }

        public string PriorityLevel { get; set; } // Low, Medium, High, Critical

        [DataType(DataType.Date)]
        public DateTime RequestDate { get; set; } // 12/3/26

        public string MaintenanceStatus { get; set; } // Logged, In Progress, etc.

        public string AssignedTechnician { get; set; }

        [EmailAddress]
        public string ContactEmail { get; set; }
    }
}