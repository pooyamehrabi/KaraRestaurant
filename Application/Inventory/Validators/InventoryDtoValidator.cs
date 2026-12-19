using Application.Inventory.Dtos;
using Domain.Organizations.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Inventory.Validators
{
	public class InventoryDtoValidator : AbstractValidator<InventoryDto>
	{
		public InventoryDtoValidator()
		{
			RuleFor(i => i.InventoryName)
				.NotEmpty().WithMessage("وارد کردن نام انبار الزامی است");

			RuleFor(i => i.OrganizationId)
				.NotNull().WithMessage("انتخاب سازمان الزامی است");
		}
	}
}
