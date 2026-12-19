using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Dtos
{
	public class CaptchaValidateRequestDto
	{
		public string CaptchaId { get; set; }
		public string CaptchaText { get; set; }
	}
}
