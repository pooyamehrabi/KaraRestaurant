using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Security.Entities
{
    public class UserFunction
    {
        public Guid UserId { get; set; }
        public int FunctionId { get; set; }
        public User Users { get; set; }
        public Function Function { get; set; }
    }
}
