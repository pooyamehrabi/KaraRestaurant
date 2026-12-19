using Application.Organizations.Dtos;
using Application.Organizations.Repositories;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Menu.Entities;
using Domain.Organizations.Entities;
using Domain.Security.Entities;
using Microsoft.EntityFrameworkCore;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Infrastructure.Persistence.Repositories
{
    public class PersonRepository : IPersonRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper; 

        public PersonRepository(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<OperationResult<Guid>> AddNewPerson(PersonDto person)
        {
            OperationResult<Guid> op = new OperationResult<Guid>("Add New Person");
            try
            {
                List<string> errors = new List<string>();

                if (await _context.People.AnyAsync(x => x.NationalCode == person.NationalCode))
                    errors.Add("کد ملی قبلاً ثبت شده است.");

                if (await _context.People.AnyAsync(x => x.CardNo == person.CardNo))
                    errors.Add("شماره کارت قبلاً ثبت شده است.");

                if (await _context.People.AnyAsync(x => x.PersonnelCode == person.PersonnelCode))
                    errors.Add("کد پرسنلی قبلاً ثبت شده است.");

                if (errors.Any())
                    return op.ToFail(string.Join(" ", errors));

                Person p = new Person
                {
                    PersonId = Guid.NewGuid(),
                    OrganizationId = person.OrganizationId,
                    PersonName = person.PersonName,
                    PersonFamily = person.PersonFamily,
                    FatherName = person.FatherName,
                    BirthPlace = person.BirthPlace,
                    NationalCode = person.NationalCode,
                    BirthDate = person.BirthDate,
                    Gender = person.Gender,
                    PhoneNo = person.PhoneNo,
                    Email = person.Email,
                    IsActive = person.IsActive,
                    CardNo = person.CardNo,
                    PersonnelCode = person.PersonnelCode,
                    Balance = person.Balance,
                    EmploymentDate = person.EmploymentDate,
                    ReleaseDate = person.ReleaseDate,
                    PersonType = person.PersonType,
                    ReservationNeed = person.ReservationNeed,
                    MaxGetFood = person.MaxGetFood,
					IsSystem = false
				};
                _context.People.Add(p);
                await _context.SaveChangesAsync();
                return op.ToSuccess("عملیات با موفقیت انجام شد.", p.PersonId);
            }
            catch (Exception ex)
            {
                return op.ToFail("عملیات ثبت انجام نشد." + ex.Message, Guid.Empty);
            }
        }

        public async Task<OperationResult<Guid>> DeletePerson(Guid PersonId)
        {
            OperationResult<Guid> op = new OperationResult<Guid>("Delete Person");

            try
            {
                var p = await _context.People.FirstOrDefaultAsync(x => x.PersonId == PersonId);
                if (p == null)
                {
                    return op.ToFail("موردی برای نمایش پیدا نشد", PersonId);
                }

				if (p.IsSystem)
					return op.ToFail("پرسنل سیستمی قابل حذف نیست.", PersonId);

				bool hasUserAccount = await _context.Users.AnyAsync(u => u.PersonId == PersonId);
				if (hasUserAccount)
					return op.ToFail("برای این پرسنل حساب کاربری ایجاد شده است و قابل حذف نیست.", PersonId);


				_context.People.Remove(p);
                await _context.SaveChangesAsync();
                return op.ToSuccess("عملیات با موفقیت انجام شد.", PersonId);
            }
            catch (Exception ex)
            {
                return op.ToFail("عملیات حذف انجام نشد." + ex.Message, PersonId);

            }
        }

        public async Task<List<PersonDto>> GetAllPerson()
        {
            var people = await _context.People.Select(p => new PersonDto
            {
                PersonId = p.PersonId,
				OrganizationId = p.OrganizationId,
				OrganizationName = p.Organization.OrganizationName,
				PersonName = p.PersonName,
                PersonFamily = p.PersonFamily,
                FatherName = p.FatherName,
                BirthPlace = p.BirthPlace,
                NationalCode = p.NationalCode,
                BirthDate = p.BirthDate,
                Gender = p.Gender,
                PhoneNo = p.PhoneNo,
                Email = p.Email,
                IsActive = p.IsActive,
                CardNo = p.CardNo,
                PersonnelCode = p.PersonnelCode,
                Balance = p.Balance,
                EmploymentDate = p.EmploymentDate,
                ReleaseDate = p.ReleaseDate,
                ReservationNeed = p.ReservationNeed,
                MaxGetFood = p.MaxGetFood
            }).ToListAsync();


            return people;
        }

        public async Task<List<PersonDto>> GetPersonByFilter(PersonFilterDto filter)
        {
            var q = _context.People.AsQueryable().Where(p => !p.IsSystem);
            if (!string.IsNullOrWhiteSpace(filter.PersonNameLike))
            {
                q = q.Where(p =>  p.PersonName.Contains(filter.PersonNameLike));
            }
            if (!string.IsNullOrWhiteSpace(filter.PersonFamilyLike))
            {
                q = q.Where(p => p.PersonFamily.Contains(filter.PersonFamilyLike));
            }
            if (!string.IsNullOrWhiteSpace(filter.NationalCodeLike))
            {
                q = q.Where(p => p.NationalCode.Contains(filter.NationalCodeLike));
            }
            if (!string.IsNullOrWhiteSpace(filter.CardNoLike))
            {
                q = q.Where(p => p.CardNo.Contains(filter.CardNoLike));
            }
            if (!string.IsNullOrWhiteSpace(filter.PersonnelCodeLike))
            {
                q = q.Where(p => p.PersonnelCode.Contains(filter.PersonnelCodeLike));
            }
            var dto = await q.ProjectTo<PersonDto>(_mapper.ConfigurationProvider).ToListAsync();

            return dto;
        }

		public async Task<PersonDto?> GetPersonById(Guid personId)
		{
			OperationResult<Guid> op = new OperationResult<Guid>("selected Person");
			var p = await _context.People.Include(x => x.Organization).FirstOrDefaultAsync(x => x.PersonId == personId && !x.IsSystem);

            if (p == null)
                return null;

            return new PersonDto
            {
                PersonId = p.PersonId,
				OrganizationId = p.OrganizationId,
				OrganizationName = p.Organization.OrganizationName,
				PersonName = p.PersonName,
                PersonFamily = p.PersonFamily,
                FatherName = p.FatherName,
                NationalCode = p.NationalCode,
                BirthDate = p.BirthDate,
                Gender = p.Gender,
                BirthPlace = p.BirthPlace,
                PhoneNo = p.PhoneNo,
                Email = p.Email,
                CardNo = p.CardNo,
                PersonnelCode = p.PersonnelCode,
                IsActive = p.IsActive,
                EmploymentDate = p.EmploymentDate,
                ReleaseDate = p.ReleaseDate,
                PersonType = p.PersonType,
                ReservationNeed = p.ReservationNeed,
                MaxGetFood = p.MaxGetFood

            };
		}

		public async Task<OperationResult<Guid>> UpdatePerson(PersonDto person)
		{
			OperationResult<Guid> op = new OperationResult<Guid>("Update Person");

			try
			{
				List<string> errors = new List<string>();

				if (await _context.People.AnyAsync(x => x.NationalCode == person.NationalCode && x.PersonId != person.PersonId))
					errors.Add("کد ملی قبلاً ثبت شده است.");

				if (await _context.People.AnyAsync(x => x.CardNo == person.CardNo && x.PersonId != person.PersonId))
					errors.Add("شماره کارت قبلاً ثبت شده است.");

				if (await _context.People.AnyAsync(x => x.PersonnelCode == person.PersonnelCode && x.PersonId != person.PersonId))
					errors.Add("کد پرسنلی قبلاً ثبت شده است.");

				if (errors.Any())
					return op.ToFail(string.Join(" ", errors), person.PersonId);

				var p = await _context.People.FirstOrDefaultAsync(x => x.PersonId == person.PersonId);
				if (p == null)
					return op.ToFail("رکوردی پیدا نشد.", person.PersonId);

				if (p.IsSystem)
					return op.ToFail("پرسنل سیستمی قابل ویرایش نیست.", person.PersonId);

				var user = await _context.Users.FirstOrDefaultAsync(u => u.PersonId == p.PersonId);

				if (person.IsActive && !p.IsActive)
				{
					if (p.ReleaseDate != null && person.ReleaseDate != null)
					{
						return op.ToFail(
							"امکان فعال‌سازی پرسنل به علت وجود تاریخ پایان همکاری امکان پذیر نمی‌باشد، ابتدا تاریخ پایان همکاری را پاک کنید تا ویرایش انجام شود.",
							person.PersonId
						);
					}

					p.ReleaseDate = null;
					p.IsActive = true;
					if (user != null) user.IsActive = true;

					UpdatePersonFields(p, person);
					await _context.SaveChangesAsync();

					return op.ToSuccess($"پرسنل '{p.PersonName} {p.PersonFamily}' و کاربری وی فعال گردید.", p.PersonId);
				}
				else if (person.ReleaseDate != null && (!p.ReleaseDate.HasValue || p.ReleaseDate != person.ReleaseDate))
				{
					p.IsActive = false;
					p.ReleaseDate = person.ReleaseDate;
					if (user != null) user.IsActive = false;

					UpdatePersonFields(p, person);
					await _context.SaveChangesAsync();

					return op.ToSuccess($"پرسنل '{p.PersonName} {p.PersonFamily}' و کاربری وی به علت پایان همکاری غیرفعال گردید.", p.PersonId);
				}
				else if (
					p.IsActive != person.IsActive ||
					p.ReleaseDate != person.ReleaseDate ||
					HasOtherFieldChanges(p, person) 
				)
				{
					p.IsActive = person.IsActive;
					p.ReleaseDate = person.ReleaseDate;
					if (user != null) user.IsActive = person.IsActive;

					UpdatePersonFields(p, person);
					await _context.SaveChangesAsync();

					return op.ToSuccess("بروزرسانی با موفقیت انجام شد.", p.PersonId);
				}
				else
				{
					return op.ToSuccess("هیچ تغییری برای بروزرسانی وجود ندارد.", p.PersonId);
				}
			}
			catch (Exception ex)
			{
				return op.ToFail(
					$"عملیات بروزرسانی انجام نشد. {ex.Message} - {ex.InnerException?.Message}",
					person.PersonId
				);
			}
		}

		private void UpdatePersonFields(Person p, PersonDto person)
		{
			p.OrganizationId = person.OrganizationId;
			p.PersonName = person.PersonName;
			p.PersonFamily = person.PersonFamily;
			p.FatherName = person.FatherName;
			p.BirthPlace = person.BirthPlace;
			p.NationalCode = person.NationalCode;
			p.BirthDate = person.BirthDate;
			p.Gender = person.Gender;
			p.PhoneNo = person.PhoneNo;
			p.Email = person.Email;
			p.CardNo = person.CardNo;
			p.PersonnelCode = person.PersonnelCode;
			p.Balance = person.Balance;
			p.EmploymentDate = person.EmploymentDate;
			p.PersonType = person.PersonType;
			p.ReservationNeed = person.ReservationNeed;
			p.MaxGetFood = person.MaxGetFood;
		}

		private bool HasOtherFieldChanges(Person p, PersonDto person)
		{
			return
				p.OrganizationId != person.OrganizationId ||
				p.PersonName != person.PersonName ||
				p.PersonFamily != person.PersonFamily ||
				p.FatherName != person.FatherName ||
				p.BirthPlace != person.BirthPlace ||
				p.NationalCode != person.NationalCode ||
				p.BirthDate != person.BirthDate ||
				p.Gender != person.Gender ||
				p.PhoneNo != person.PhoneNo ||
				p.Email != person.Email ||
				p.CardNo != person.CardNo ||
				p.PersonnelCode != person.PersonnelCode ||
				p.Balance != person.Balance ||
				p.EmploymentDate != person.EmploymentDate ||
				p.PersonType != person.PersonType ||
				p.ReservationNeed != person.ReservationNeed ||
				p.MaxGetFood != person.MaxGetFood;
		}

		public async Task<List<PersonDto>> GetPersonsByUserIdsAsync(List<Guid> userIds)
		{
			return await _context.Users
				.Where(u => userIds.Contains(u.UserId) && u.PersonId != null)
				.Select(u => new PersonDto
				{
					PersonId = u.Person.PersonId,
					OrganizationId = u.Person.OrganizationId,
					OrganizationName = u.Person.Organization.OrganizationName,
					PersonName = u.Person.PersonName,
					PersonFamily = u.Person.PersonFamily,
					FatherName = u.Person.FatherName,
					BirthPlace = u.Person.BirthPlace,
					NationalCode = u.Person.NationalCode,
					BirthDate = u.Person.BirthDate,
					Gender = u.Person.Gender,
					PhoneNo = u.Person.PhoneNo,
					Email = u.Person.Email,
					IsActive = u.Person.IsActive,
					CardNo = u.Person.CardNo,
					PersonnelCode = u.Person.PersonnelCode,
					Balance = u.Person.Balance,
					EmploymentDate = u.Person.EmploymentDate,
					ReleaseDate = u.Person.ReleaseDate,
					PersonType = u.Person.PersonType,
					ReservationNeed = u.Person.ReservationNeed,
					MaxGetFood = u.Person.MaxGetFood,
					IsSystem = u.Person.IsSystem
				})
				.ToListAsync();
		}


	}
}
