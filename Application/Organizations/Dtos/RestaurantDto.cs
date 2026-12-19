using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Organizations.Dtos
{
	public class RestaurantDto
	{
		public Guid RestaurantId { get; set; }
		public int? OrganizationId { get; set; }
		public string RestaurantName { get; set; }
		public string? PhoneNo { get; set; }
		public string? Address { get; set; }
		public bool IsActive { get; set; }
		public string? OrganizationName { get; set; }
	}
}
