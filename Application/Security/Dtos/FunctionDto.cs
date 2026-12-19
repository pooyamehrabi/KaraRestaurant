using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Dtos
{
	public class FunctionDto
	{
		public int FunctionId { get; set; }
		public int? ParentId { get; set; }
		public string FunctionTitle { get; set; }
		public string? Href { get; set; }
		public bool IsActive { get; set; }
		public bool IsMenu { get; set; }
		public string? Icon { get; set; }
		public int Order { get; set; }
		public int? Level { get; set; }
	}
}
