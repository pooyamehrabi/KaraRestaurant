using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Dtos
{
    public class UserFilterDto
    {
        public string? DisplayNameLike { get; set; }
        public string? UserNameLike { get; set; }
    }
}
