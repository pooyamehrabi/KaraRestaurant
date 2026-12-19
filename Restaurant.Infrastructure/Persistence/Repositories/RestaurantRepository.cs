using Application.Organizations.Dtos;
using Application.Organizations.Repositories;
using Application.Security.Dtos;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Organizations.Entities;
using Domain.Security.Entities;
using Microsoft.EntityFrameworkCore;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Infrastructure.Persistence.Repositories
{
	public class RestaurantRepository : IRestaurantRepository
	{
		private readonly ApplicationDbContext _context;
		private readonly IMapper _mapper;
		public RestaurantRepository(ApplicationDbContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}

		public async Task<OperationResult<Guid>> AddNewRestaurant(RestaurantDto restaurant)
		{
			OperationResult<Guid> op = new OperationResult<Guid>("Add New Restaurant");
			try
			{
				List<string> errors = new List<string>();

				if (await _context.Restaurants.AnyAsync(x => x.RestaurantName == restaurant.RestaurantName))
					errors.Add("نام رستوران قبلاً ثبت شده است.");

				if (errors.Any())
					return op.ToFail(string.Join(" ", errors));

				Domain.Organizations.Entities.Restaurant r = new Domain.Organizations.Entities.Restaurant
				{
					RestaurantId = Guid.NewGuid(),
					OrganizationId = restaurant.OrganizationId,
					RestaurantName = restaurant.RestaurantName,
					Address = restaurant.Address,
					PhoneNo = restaurant.PhoneNo,
					IsActive = restaurant.IsActive
				};
				_context.Restaurants.Add(r);
				await _context.SaveChangesAsync();
				return op.ToSuccess("عملیات با موفقیت انجام شد.", r.RestaurantId);
			}
			catch (Exception ex)
			{
				return op.ToFail("عملیات ثبت انجام نشد." + ex.Message);
			}
		}

		public async Task<OperationResult<Guid>> DeleteRestaurant(Guid restaurantId)
{
			OperationResult<Guid> op = new OperationResult<Guid>("Delete Restaurant");

			try
			{
				var r = await _context.Restaurants.FirstOrDefaultAsync(x => x.RestaurantId == restaurantId);
				if (r == null)
				{
					return op.ToFail("موردی برای نمایش پیدا نشد", restaurantId);
				}
				_context.Restaurants.Remove(r);
				await _context.SaveChangesAsync();
				return op.ToSuccess("عملیات با موفقیت انجام شد.", restaurantId);
			}
			catch (Exception ex)
			{
				return op.ToFail("عملیات حذف انجام نشد." + ex.Message, restaurantId);

			}
		}

		public async Task<List<RestaurantDto>> GetAllRestaurant()
{
			var restaurant = await _context.Restaurants.Select(r => new RestaurantDto
			{
				RestaurantId = r.RestaurantId,
				OrganizationId = r.OrganizationId,
				OrganizationName = r.Organization.OrganizationName,
				RestaurantName = r.RestaurantName,
				Address = r.Address,
				PhoneNo = r.PhoneNo,
				IsActive = r.IsActive
			}).ToListAsync();


			return restaurant;
		}

		public async Task<List<RestaurantDto>> GetRestaurantByFilter(RestaurantFilterDto filter)
		{
			var r = _context.Restaurants.AsQueryable();
			if (!string.IsNullOrWhiteSpace(filter.RestaurantNameLike))
			{
				r = r.Where(x => x.RestaurantName.Contains(filter.RestaurantNameLike));
			}
			var dto = await r.ProjectTo<RestaurantDto>(_mapper.ConfigurationProvider).ToListAsync();

			return dto;
		}

		public async Task<RestaurantDto?> GetRestaurantById(Guid restaurantId)
		{
			var r = await _context.Restaurants.Include(x => x.Organization).FirstOrDefaultAsync(p => p.RestaurantId == restaurantId);

			if (r == null)
			{
				return null;
			}

			var dto = new RestaurantDto
			{
				RestaurantId = r.RestaurantId,
				OrganizationId = r.OrganizationId,
				RestaurantName = r.RestaurantName,
				PhoneNo = r.PhoneNo,
				Address = r.Address,
				IsActive = r.IsActive,
				OrganizationName = r.Organization?.OrganizationName ?? string.Empty,
			};

			return dto;
		}

		public async Task<OperationResult<Guid>> UpdateRestaurant(RestaurantDto restaurant)
		{
			OperationResult<Guid> op = new OperationResult<Guid>("Update Restaurant");
			try
			{
				List<string> errors = new List<string>();

				if (await _context.Restaurants.AnyAsync(x => x.RestaurantName == restaurant.RestaurantName && x.RestaurantId != restaurant.RestaurantId))
					errors.Add("نام رستوران قبلاً ثبت شده است.");

				if (errors.Any())
					return op.ToFail(string.Join(" ", errors), restaurant.RestaurantId);

				var r = await _context.Restaurants.FirstOrDefaultAsync(x => x.RestaurantId == restaurant.RestaurantId);

				if (r == null)
					return op.ToFail("رکوردی پیدا نشد.", restaurant.RestaurantId);

				r.OrganizationId = restaurant.OrganizationId;
				r.RestaurantName = restaurant.RestaurantName;
				r.Address = restaurant.Address;
				r.PhoneNo = restaurant.PhoneNo;
				r.IsActive = restaurant.IsActive;
				await _context.SaveChangesAsync();
				return op.ToSuccess("بروزرسانی با موفقیت انجام شد.", r.RestaurantId);
			}
			catch (Exception ex)
			{
				return op.ToFail("عملیات بروزرسانی انجام نشد." + ex.Message, restaurant.RestaurantId);
			}
		}
	}
}
