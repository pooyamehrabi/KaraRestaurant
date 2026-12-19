using Application.Common.Services;
using Domain.Security.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        public Guid UserId { get; }

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            var user = httpContextAccessor.HttpContext?.User;

            if (user?.FindFirst("PersonId")?.Value is string personIdStr && Guid.TryParse(personIdStr, out var personId))
            {
                UserId = personId;
            }
            else
            {
                UserId = Guid.Empty;
                //throw new UnauthorizedAccessException("PersonId claim is missing or invalid.");
            }
        }
    }
}
