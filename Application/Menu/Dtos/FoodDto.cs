using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Menu.Dtos
{
	public class FoodDto
	{
		public int FoodID { get; set; }
		public int CategoryID { get; set; }
		public string FoodName { get; set; }
		public string FoodType { get; set; }
		public string? Description { get; set; }
		public string? ImageURL { get; set; }
		public decimal? BasePrice { get; set; }
		public bool IsActive { get; set; }
	}
}
