using Domain.Common.EntitiesBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Security.Entities
{
    public class Role : BaseEntity
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string? Description { get; set; }
        public int? ParentId { get; set; }
        public bool IsManagementRole { get; set; }
        public List<RoleFunction> RoleFunctions { get; set; }
        public virtual List<UserRole> UserRoles { get; set; }
    }
}
