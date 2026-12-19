using Domain.Common.EntitiesBase;
using Domain.Organizations.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Security.Entities
{
    public class User : BaseEntity
    {
        public Guid UserId { get; set; }
        public Guid? PersonId { get; set; }
        public string DisplayName { get; set; }
        public bool IsActive { get; set; }
        public string UserName { get; set; }
        public string PasswordHash { get; set; }
        public bool TwoFactorEnabled { get; set; }
        public DateTime? LockedStartTime { get; set; }
        public DateTime? LockedEndTime { get; set; }
        public Person Person { get; set; }
        public List<UserFunction> UserFunctions { get; set; }
        public virtual List<UserRole> UserRoles { get; set; }
	}
}
