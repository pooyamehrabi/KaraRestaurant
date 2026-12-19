using Application.Security.Dtos;
using Application.Security.Services;
using Microsoft.AspNetCore.Mvc;

namespace KaraRestaurant.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class CaptchaController : ControllerBase
	{
		private readonly ICaptchaService _captchaService;

		public CaptchaController(ICaptchaService captchaService)
		{
			_captchaService = captchaService;
		}

		[HttpGet]
		public ActionResult<CaptchaDto> GetCaptcha()
		{
			var captcha = _captchaService.GenerateCaptcha();
			return Ok(captcha);
		}

		[HttpPost("validate")]
		public IActionResult ValidateCaptcha([FromBody] CaptchaValidateRequestDto request)
		{
			var isValid = _captchaService.ValidateCaptcha(request);

			if (isValid)
				return Ok(new { success = true, message = "کپچا معتبر است." });

			return BadRequest(new { success = false, message = "کپچا نامعتبر یا منقضی شده است." });
		}
	}
}
