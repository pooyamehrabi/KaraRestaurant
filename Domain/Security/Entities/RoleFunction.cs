using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Security.Entities
{
    public class RoleFunction
    {
        public int RoleId { get; set; }
        public int FunctionId { get; set; }
        public Role Role { get; set; }
        public Function Function { get; set; }
    }
}
