using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentsManagement.Shared.Models
{
    public class ApplicationRole : IdentityRole
    {
        public string? Description { get; set; } 
        public string? CreatedById { get; set; }
        public virtual ApplicationUser? CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? ReviewedById { get; set; }
        public ApplicationUser? ReviewedBy { get; set; }

    }
}
