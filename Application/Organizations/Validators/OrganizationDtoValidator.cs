using Application.Organizations.Dtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Organizations.Validators
{
    public class OrganizationDtoValidator : AbstractValidator<OrganizationDto>
    {
        public OrganizationDtoValidator() 
        {
            RuleFor(o => o.OrganizationName)
                .NotEmpty().WithMessage("وارد کردن نام سازمان الزامی است");

			RuleFor(o => o.PhoneNo)
				.Matches(@"^\d+$").WithMessage("شماره موبایل باید فقط شامل عدد باشد")
				.When(o => !string.IsNullOrWhiteSpace(o.PhoneNo));

			RuleFor(o => o.Email)
				.Matches(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$").WithMessage("ایمیل وارد شده معتبر نیست")
				.When(o => !string.IsNullOrWhiteSpace(o.Email));
		}
    }
}
