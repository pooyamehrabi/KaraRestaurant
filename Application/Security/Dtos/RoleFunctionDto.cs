using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Dtos
{
	public class RoleFunctionDto
	{
		public int RoleId { get; set; }
		public List<int> FunctionIds { get; set; }
	}
}
