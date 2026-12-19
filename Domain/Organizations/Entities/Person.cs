using Domain.Common.EntitiesBase;
using Domain.Orders.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Organizations.Entities
{
	public class Person : BaseEntity
	{
		public Guid PersonId { get; set; }
        public int? OrganizationId { get; set; }
        public string PersonName { get; set; }
        public string PersonFamily { get; set; }
        public string? FatherName { get; set; }
        public string? BirthPlace { get; set; }
        public string NationalCode { get; set; }
        public DateTime? BirthDate { get; set; }
        public bool? Gender { get; set; }
        public string? PhoneNo { get; set; }
        public string? Email { get; set; }
        public bool IsActive { get; set; }
        public string CardNo { get; set; }
        public string PersonnelCode { get; set; }
        public decimal? Balance { get; set; }
        public DateTime? EmploymentDate { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public string? PersonType { get; set; }
        public bool ReservationNeed { get; set; }
        public int MaxGetFood { get; set; }
		public bool IsSystem { get; set; }
		public Organization Organization { get; set; }
        public virtual List<Reservation> Reservation { get; set; }

    }
}
