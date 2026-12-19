using Application.Security.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Services
{
	public interface ICaptchaService
	{
		CaptchaDto GenerateCaptcha();
		bool ValidateCaptcha(CaptchaValidateRequestDto request);
	}
}
