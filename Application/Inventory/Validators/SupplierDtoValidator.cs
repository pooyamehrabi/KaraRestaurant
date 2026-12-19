using Application.Inventory.Dtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Inventory.Validators
{
	public class SupplierDtoValidator : AbstractValidator<SupplierDto>
	{
		public SupplierDtoValidator()
		{
			RuleFor(s => s.SupplierName)
				.NotEmpty().WithMessage("وارد کردن نام تامین کننده الزامی است");

			RuleFor(s => s.PhoneNo)
				.Matches(@"^\d+$").WithMessage("شماره تماس باید فقط شامل عدد باشد")
				.When(s => !string.IsNullOrWhiteSpace(s.PhoneNo));

			RuleFor(s => s.Email)
				.Matches(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$").WithMessage("ایمیل وارد شده معتبر نیست")
				.When(s => !string.IsNullOrWhiteSpace(s.Email));
		}
	}
}
