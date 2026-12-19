using Application.Organizations.Dtos;
using Application.Organizations.Repositories;
using Application.Organizations.Services;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class OrganizationService : IOrganizationService
    {
        private readonly IOrganizationRepository _organizationRepository;
        public OrganizationService(IOrganizationRepository organizationRepository)
        {
            _organizationRepository = organizationRepository;
        }
        public async Task<OperationResult<int>> AddNewOrganization(OrganizationDto organization)
        {
            return await _organizationRepository.AddNewOrganization(organization);
        }

        public async Task<OperationResult<int>> DeleteOrganization(int organizationId)
        {
            return await _organizationRepository.DeleteOrganization(organizationId);
        }

        public async Task<List<OrganizationDto>> GetAllOrganization()
        {
            return await _organizationRepository.GetAllOrganization();
        }

        public async Task<List<OrganizationDto>> GetOrganizationByFilter(OrganizationFilterDto filter)
        {
            return await _organizationRepository.GetOrganizationByFilter(filter);
        }

		public async Task<OrganizationDto?> GetOrganizationById(int organizationId)
		{
            return await _organizationRepository.GetOrganizationById(organizationId);
		}

		public async Task<OperationResult<int>> UpdateOrganization(OrganizationDto organization)
        {
            return await _organizationRepository.UpdateOrganization(organization);
        }
    }
}
