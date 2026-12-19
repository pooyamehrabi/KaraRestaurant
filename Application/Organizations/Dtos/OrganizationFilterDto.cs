using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Organizations.Dtos
{
    public class OrganizationFilterDto
    {
        public int? OrganizationIdLike { get; set; }
        public string? OrganizationNameLike { get; set; }
    }
}
