using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Dtos
{
	public class CaptchaDto
	{
		public string CaptchaId { get; set; }
		public string CaptchaBase64 { get; set; }
		public string CaptchaText { get; set; }
	}
}
