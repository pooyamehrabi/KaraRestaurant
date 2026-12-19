using Application.Organizations.Dtos;
using Application.Organizations.Repositories;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Organizations.Entities;
using Microsoft.EntityFrameworkCore;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Infrastructure.Persistence.Repositories
{
    public class OrganizationRepository : IOrganizationRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        public OrganizationRepository(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<OperationResult<int>> AddNewOrganization(OrganizationDto organization)
        {
            OperationResult<int> op = new OperationResult<int>("Add New Organization");
            try
            {
                List<string> errors = new List<string>();

                if (await _context.Organizations.AnyAsync(x => x.OrganizationName == organization.OrganizationName))
                    errors.Add("نام سازمان قبلاً ثبت شده است.");

                if (errors.Any())
                    return op.ToFail(string.Join(" ", errors));

                Organization o = new Organization
                {
                    OrganizationName = organization.OrganizationName,
                    Address = organization.Address,
                    PhoneNo = organization.PhoneNo,
                    Email = organization.Email,
                    IsActive = organization.IsActive
                };
                _context.Organizations.Add(o);
                await _context.SaveChangesAsync();
                return op.ToSuccess("عملیات با موفقیت انجام شد.", o.OrganizationId);
            }
            catch (Exception ex)
            {
                return op.ToFail("عملیات ثبت انجام نشد." + ex.Message);
            }
        }

        public async Task<OperationResult<int>> DeleteOrganization(int organizationId)
        {
            OperationResult<int> op = new OperationResult<int>("Delete Organization");

            try
            {
                var o = await _context.Organizations.AsNoTracking().FirstOrDefaultAsync(x => x.OrganizationId == organizationId);
                if (o == null)
                {
                    return op.ToFail("موردی برای نمایش پیدا نشد", organizationId);
                }

				bool hasPersons = await _context.People.AnyAsync(p => p.OrganizationId == organizationId);

				if (hasPersons)
				{
					return op.ToFail("این سازمان دارای پرسنل ثبت شده است و قابل حذف نیست.", organizationId);
				}

				bool hasRestaurants = await _context.Restaurants.AnyAsync(r => r.OrganizationId == organizationId);

				if (hasRestaurants)
				{
					return op.ToFail("این سازمان دارای رستوران ثبت شده است و قابل حذف نیست.", organizationId);
				}

				_context.Organizations.Remove(o);
                await _context.SaveChangesAsync();
                return op.ToSuccess("عملیات با موفقیت انجام شد.", organizationId);
            }
            catch (Exception ex)
            {
                return op.ToFail("عملیات حذف انجام نشد." + ex.Message, organizationId);

            }
        }

        public async Task<List<OrganizationDto>> GetAllOrganization()
        {
            var organization = await _context.Organizations.Select(o => new OrganizationDto
            {
                OrganizationId = o.OrganizationId,
                OrganizationName = o.OrganizationName,
                Address = o.Address,
                PhoneNo = o.PhoneNo,
                Email = o.Email,
                IsActive = o.IsActive
            }).ToListAsync();


            return organization;
        }

        public async Task<List<OrganizationDto>> GetOrganizationByFilter(OrganizationFilterDto filter)
        {
            var o = _context.Organizations.AsQueryable();
            if (filter.OrganizationIdLike.HasValue)
            {
                o = o.Where(x => x.OrganizationId == filter.OrganizationIdLike.Value);
            }
            if (!string.IsNullOrWhiteSpace(filter.OrganizationNameLike))
            {
                o = o.Where(x => x.OrganizationName.Contains(filter.OrganizationNameLike));
            }
            var dto = await o.ProjectTo<OrganizationDto>(_mapper.ConfigurationProvider).ToListAsync();

            return dto;
        }

		public async Task<OrganizationDto?> GetOrganizationById(int organizationId)
		{
			var o = await _context.Organizations.FirstOrDefaultAsync(x => x.OrganizationId == organizationId);

			if (o == null)
				return null;

			return new OrganizationDto
			{
				OrganizationId = o.OrganizationId,
				OrganizationName = o.OrganizationName,
				Address = o.Address,
				PhoneNo = o.PhoneNo,
				Email = o.Email,
				IsActive = o.IsActive
			};
		}

		public async Task<OperationResult<int>> UpdateOrganization(OrganizationDto organization)
        {
            OperationResult<int> op = new OperationResult<int>("Update Organization");
            try
            {
                List<string> errors = new List<string>();

                if (await _context.Organizations.AnyAsync(x => x.OrganizationName == organization.OrganizationName && x.OrganizationId != organization.OrganizationId))
                    errors.Add("نام سازمان قبلاً ثبت شده است.");

                if (errors.Any())
                    return op.ToFail(string.Join(" ", errors), organization.OrganizationId);

                var o = await _context.Organizations.FirstOrDefaultAsync(x => x.OrganizationId == organization.OrganizationId);

                if (o == null)
                    return op.ToFail("رکوردی پیدا نشد.", organization.OrganizationId);

                o.OrganizationName = organization.OrganizationName;
                o.Address = organization.Address;
                o.PhoneNo = organization.PhoneNo;
                o.Email = organization.Email;
                o.IsActive = organization.IsActive;
                await _context.SaveChangesAsync();
                return op.ToSuccess("بروزرسانی با موفقیت انجام شد.", o.OrganizationId);
            }
            catch (Exception ex)
            {
                return op.ToFail("عملیات بروزرسانی انجام نشد." + ex.Message, organization.OrganizationId);
            }
        }
    }
}
