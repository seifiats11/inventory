using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.models
{
    internal class Product
    {
        [Key]
        public int ProductID { get; set; }

        public string Name { get; set; } // تم التصحيح من int إلى string

        public string Description { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public int? SupplierID { get; set; }

        [ForeignKey("SupplierID")]
        public virtual Supplier Supplier { get; set; } // تم التصحيح

        // خاصية محسوبة للحصول على اسم المورد
        public string SupplierName => Supplier?.Name;

    }
}
