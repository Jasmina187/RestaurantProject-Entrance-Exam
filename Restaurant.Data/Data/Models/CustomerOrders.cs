using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Data.Data.Models
{
    public class CustomerOrders
    {
        [Key]
        public int CustomerOrderId { get; set; }

        [ForeignKey("Tables")]
        public int Table_Id { get; set; }
        public Tables Tables { get; set; }

        [ForeignKey("Employees")]
        public int Employees_Id { get; set; }
        public Employees Employees { get; set; }

        [ForeignKey("Customers")]
        public int Customer_Id { get; set; }
        public Customers Customers { get; set; }

        [Required]
        public DateTime OrderDate { get; set; }

        [Required]
        public decimal TotalAmount { get; set; }


    }
}
