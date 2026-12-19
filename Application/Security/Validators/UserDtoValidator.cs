using Application.Security.Dtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Validators
{
    public class UserDtoValidator : AbstractValidator<UserDto>
    {
        public UserDtoValidator() 
        {
            RuleFor(u => u.PersonId)
				.NotNull().WithMessage("انتخاب یک پرسنل الزامی است")
	            .NotEqual(Guid.Empty).WithMessage("انتخاب یک پرسنل الزامی است");

			RuleFor(u => u.DisplayName)
                .NotEmpty().WithMessage("وارد کردن نام نمایشی الزامی است");

            RuleFor(u => u.UserName)
                .NotEmpty().WithMessage("وارد کردن نام کاربری الزامی است");

            RuleFor(u => u.Password)
                .NotEmpty().When(u => u.UserId == Guid.Empty).WithMessage("وارد کرد رمز عبور الزامی است");
        }
    }
}
