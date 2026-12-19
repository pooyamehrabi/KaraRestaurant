using Domain.Common.EntitiesBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Organizations.Entities
{
	public class Organization : BaseEntity
	{
		public int OrganizationId { get; set; }
		public string OrganizationName { get; set; }
		public string? Address { get; set; }
		public string? PhoneNo { get; set; }
		public string? Email { get; set; }
		public bool IsActive { get; set; }
		public virtual List<Person> Person { get; set; }
		public virtual List<Restaurant> Restaurants { get; set; }
	}
}
