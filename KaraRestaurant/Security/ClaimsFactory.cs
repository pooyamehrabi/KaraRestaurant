using Application.Security.Dtos;
using KaraRestaurant.Security;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Web.Security
{
	public class ClaimsFactory : IClaimsFactory
	{
		private readonly ILogger<ClaimsFactory>? _logger;

		public ClaimsFactory(ILogger<ClaimsFactory>? logger = null)
		{
			_logger = logger;
		}

		public ClaimsPrincipal Create(UserDto user)
		{
			if (user == null)
			{
				_logger?.LogWarning("ClaimsFactory.Create called with null user");
				throw new ArgumentNullException(nameof(user));
			}

			var claims = new List<Claim>();

			// Claim: NameIdentifier (unique id)
			var nameId = user.UserId != Guid.Empty ? user.UserId.ToString() : (user.UserName ?? Guid.NewGuid().ToString());
			claims.Add(new Claim(ClaimTypes.NameIdentifier, nameId));

			// Also add PersonId claim for CurrentUserService compatibility
			claims.Add(new Claim("PersonId", nameId));

			// Claim: Name (username)
			if (!string.IsNullOrWhiteSpace(user.UserName))
			{
				claims.Add(new Claim(ClaimTypes.Name, user.UserName));
				claims.Add(new Claim("userName", user.UserName));
			}

			// Claim: displayName (fallback to UserName then "admin")
			var displayName = !string.IsNullOrWhiteSpace(user.DisplayName)
				? user.DisplayName
				: (!string.IsNullOrWhiteSpace(user.UserName) ? user.UserName : "کاربر");
			claims.Add(new Claim("displayName", displayName));

			// Additional personal info claims (PersonName, PersonFamily, CardNo) if present
			if (!string.IsNullOrWhiteSpace(user.PersonName))
			{
				claims.Add(new Claim("personName", user.PersonName));
			}

			if (!string.IsNullOrWhiteSpace(user.PersonFamily))
			{
				claims.Add(new Claim("personFamily", user.PersonFamily));
			}

			if (!string.IsNullOrWhiteSpace(user.CardNo))
			{
				claims.Add(new Claim("cardNo", user.CardNo));
			}

			// Active flag as a claim (useful for quick checks)
			claims.Add(new Claim("isActive", user.IsActive ? "true" : "false"));

			// TwoFactorEnabled flag
			claims.Add(new Claim("twoFactorEnabled", user.TwoFactorEnabled ? "true" : "false"));

			// Locked times (if present) as ISO strings
			if (user.LockedStartTime.HasValue)
			{
				claims.Add(new Claim("lockedStartTime", user.LockedStartTime.Value.ToString("o")));
			}

			if (user.LockedEndTime.HasValue)
			{
				claims.Add(new Claim("lockedEndTime", user.LockedEndTime.Value.ToString("o")));
			}

			// Roles
			if (user.Roles != null)
			{
				foreach (var r in user.Roles)
				{
					if (!string.IsNullOrWhiteSpace(r?.RoleName))
						claims.Add(new Claim(ClaimTypes.Role, r.RoleName));
				}
			}

			// Use the Cookie authentication scheme as the identity authentication type.
			var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
			var principal = new ClaimsPrincipal(identity);

			_logger?.LogDebug("Created ClaimsPrincipal for user {UserId} with {ClaimCount} claims", nameId, claims.Count);

			return principal;
		}
	}
}
