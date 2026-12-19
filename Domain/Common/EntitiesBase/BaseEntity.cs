using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Common.EntitiesBase
{
	public abstract class BaseEntity
	{
		public DateTime Created { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? LastModified { get; set; }
		public Guid? LastModifiedBy { get; set; }
	}

}
