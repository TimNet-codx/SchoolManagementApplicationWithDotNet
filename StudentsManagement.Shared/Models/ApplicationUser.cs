using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentsManagement.Shared.Models
{
    public class ApplicationUser : IdentityUser
    {
      public string? FirstName { get; set; }
      public string? MiddleName { get; set; }
      public string? LastName { get; set; }
      public string? Photo { get; set; }
      public int GenderId { get; set; }
      public SystemCodeDetail? Gender { get; set; }

      public string? FullName => $"{FirstName} {MiddleName} {LastName}";
      
      public bool IsActive { get; set; }
      public DateTime LastActivityDate { get; set; }
      public DateTime DeactivatedOn { get; set; }
      public string? RoleId { get; set; }
      public ApplicationRole? Role { get; set; }
      
     

    }
}
