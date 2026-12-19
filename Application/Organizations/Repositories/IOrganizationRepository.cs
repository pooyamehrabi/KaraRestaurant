using Application.Organizations.Dtos;
using Application.Security.Dtos;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Organizations.Repositories
{
    public interface IOrganizationRepository
    {
        Task<OperationResult<int>> AddNewOrganization(OrganizationDto organization);
        Task<OperationResult<int>> DeleteOrganization(int organizationId);
        Task<OperationResult<int>> UpdateOrganization(OrganizationDto organization);
        Task<List<OrganizationDto>> GetAllOrganization();
        Task<List<OrganizationDto>> GetOrganizationByFilter(OrganizationFilterDto filter);
        Task<OrganizationDto?> GetOrganizationById(int organizationId);

	}
}
