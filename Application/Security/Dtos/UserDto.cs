using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Dtos
{
    public class UserDto
    {
        public Guid UserId { get; set; }
        public Guid? PersonId { get; set; }
        public string DisplayName { get; set; }
        public bool IsActive { get; set; }
        public string UserName { get; set; }
        public bool TwoFactorEnabled { get; set; }
        public DateTime? LockedStartTime { get; set; }
        public DateTime? LockedEndTime { get; set; }
		public string PersonName { get; set; }
		public string PersonFamily { get; set; }
		public string CardNo { get; set; }

		[NotMapped]
        public string Password {  get; set; }
		public List<RoleDto>? Roles { get; set; }
	}
}
