using Application.Security.Dtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Validators
{
    public class RoleDtoValidator : AbstractValidator<RoleDto>
    {
        public RoleDtoValidator() 
        {

            RuleFor(r => r.RoleName)
                .NotEmpty().WithMessage("وارد کردن نام نقش الزامی است");
        }
    }
}
