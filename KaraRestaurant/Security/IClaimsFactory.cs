using Application.Security.Dtos;
using System.Security.Claims;

namespace KaraRestaurant.Security
{
	public interface IClaimsFactory
	{
		ClaimsPrincipal Create(UserDto user);
	}
}
