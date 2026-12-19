using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Organizations.Dtos
{
    public class PersonFilterDto
    {
        public Guid? PersonIdLike { get; set; }
        public string? PersonNameLike { get; set; }
        public string? PersonFamilyLike { get; set; }
        public string? NationalCodeLike { get; set; }
        public string? CardNoLike { get; set; }
        public string? PersonnelCodeLike { get; set; }
    }
}
