using Application.Security.Dtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Validators
{
	public class FunctionDtoValidator : AbstractValidator<FunctionDto>
	{
		public FunctionDtoValidator() 
		{
			RuleFor(f => f.FunctionTitle)
				.NotEmpty().WithMessage("وارد کردن نام منو الزامی است");
		}
	}
}
