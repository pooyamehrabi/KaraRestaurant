using Application.Organizations.Dtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Organizations.Validators
{
	public class RestaurantDtoValidator : AbstractValidator<RestaurantDto>
	{
		public RestaurantDtoValidator()
		{
			RuleFor(r => r.OrganizationId)
				.GreaterThan(0).WithMessage("انتخاب سازمان الزامی است");

			RuleFor(r => r.RestaurantName)
				.NotEmpty().WithMessage("وارد کردن نام رستوران الزامی است");

			RuleFor(r => r.PhoneNo)
				.Matches(@"^\d+$").WithMessage("شماره تماس باید فقط شامل عدد باشد")
				.When(r => !string.IsNullOrWhiteSpace(r.PhoneNo));
		}
	}
}
