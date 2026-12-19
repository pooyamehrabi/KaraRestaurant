using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Dtos
{
	public class LoginDto
	{
		public Guid UserId { get; set; }
		public string UserName { get; set; }
		public string DisplayName { get; set; }
		public bool IsActive { get; set; }
		public string Token { get; set; }
		public List<RoleDto> Roles { get; set; }
	}
}
