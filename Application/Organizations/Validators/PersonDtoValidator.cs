using Application.Organizations.Dtos;
using FluentValidation;
using System;

namespace Application.Organizations.Validators
{
	public class PersonDtoValidator : AbstractValidator<PersonDto>
	{
		public PersonDtoValidator()
		{
			RuleFor(p => p.PersonName)
				.NotEmpty()
				.WithMessage("وارد کردن نام الزامی است");

			RuleFor(p => p.PersonFamily)
				.NotEmpty()
				.WithMessage("وارد کردن نام خانوادگی الزامی است");

			RuleFor(p => p.NationalCode)
				.NotEmpty()
				.WithMessage("وارد کردن کد ملی الزامی است")
				.Matches(@"^\d{10}$")
				.WithMessage("کد ملی باید 10 رقم باشد");

			RuleFor(p => p.BirthDate)
				.NotNull()
				.WithMessage("وارد کردن تاریخ تولد الزامی است")
				.LessThanOrEqualTo(DateTime.Today)
				.WithMessage("تاریخ تولد نمی‌تواند بعد از امروز باشد");

			RuleFor(p => p.PhoneNo)
				.Matches(@"^\d+$")
				.WithMessage("شماره موبایل باید فقط شامل عدد باشد")
				.When(p => !string.IsNullOrWhiteSpace(p.PhoneNo));

			RuleFor(p => p.Email)
				.EmailAddress()
				.WithMessage("ایمیل وارد شده معتبر نیست")
				.When(p => !string.IsNullOrWhiteSpace(p.Email));

			RuleFor(p => p.CardNo)
				.NotEmpty()
				.WithMessage("وارد کردن شماره کارت الزامی است");

			RuleFor(p => p.PersonnelCode)
				.NotEmpty()
				.WithMessage("وارد کردن شماره پرسنلی الزامی است");

			RuleFor(p => p.OrganizationId)
				.NotNull()
				.WithMessage("انتخاب سازمان الزامی است");

			RuleFor(p => p.EmploymentDate)
				.LessThanOrEqualTo(DateTime.Today)
				.WithMessage("تاریخ استخدام نمی‌تواند بعد از امروز باشد")
				.When(p => p.EmploymentDate.HasValue);

			RuleFor(p => p.ReleaseDate)
				.GreaterThanOrEqualTo(p => p.EmploymentDate ?? DateTime.MinValue)
				.WithMessage("تاریخ پایان همکاری نمی‌تواند قبل از تاریخ استخدام باشد")
				.When(p => p.ReleaseDate.HasValue);

			RuleFor(p => p.MaxGetFood)
				.GreaterThanOrEqualTo(0)
				.WithMessage("تعداد مجاز دریافت غذا باید حداقل 0 یا بیشتر باشد");
		}
	}
}
