using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Dtos
{
	public class FunctionAccessDto
	{
		public int FunctionId { get; set; }
		public int? ParentId { get; set; }
		public string FunctionTitle { get; set; }
		public string? Href { get; set; }
		public string? Icon { get; set; }
		public int Order { get; set; }
		public bool IsMenu { get; set; }
		public int? Level { get; set; }
		public List<FunctionAccessDto> Children { get; set; }
	}
}
