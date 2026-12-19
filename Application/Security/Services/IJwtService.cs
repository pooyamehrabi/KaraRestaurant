using Domain.Security.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Services
{
	public interface IJwtService
	{
		string GenerateToken(Guid userId, string username, List<string> roles);
	}
}
