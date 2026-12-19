using Domain.Common.EntitiesBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Menu.Entities
{
    public class Category : BaseEntity
    {
        public int CategoryId { get; set; }
        public int? ParentCategoryId { get; set; }
        public string CategoryName { get; set; }
        public string? Description { get; set; }
        public Category ParentCategory { get; set; }
        public List<Category> Childs { get; set; }
    }
}
