using Application.Inventory.Dtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Inventory.Validators
{
	public class ItemDtoValidator : AbstractValidator<ItemDto>
	{
		public ItemDtoValidator()
		{
			RuleFor(i => i.ItemName)
				.NotEmpty().WithMessage("وارد کردن نام کالا الزامی است");

			RuleFor(i => i.Unit)
				.NotEmpty().WithMessage("وارد کردن واحد اندازه گیری کالا الزامی است");
		}
	}
}
