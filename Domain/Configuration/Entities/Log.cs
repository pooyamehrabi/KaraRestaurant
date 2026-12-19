using Domain.Security.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Configuration.Entities
{
    public class Log
    {
        public int LogId { get; set; }
        public Guid UserId { get; set; }
        public string Action { get; set; }
        public DateTime ActionDate { get; set; }
        public string IPAddress { get; set; }
        public User Users {  get; set; }
    }
}
