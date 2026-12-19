using Application.Inventory.Dtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Inventory.Validators
{
	public class DocumentTypeDtoValidator : AbstractValidator<DocumentTypeDto>
	{
		public DocumentTypeDtoValidator()
		{
			RuleFor(d => d.DocumentTypeName)
				.NotEmpty().WithMessage("وارد کردن نام سند الزامی است");
		}
	}
}
