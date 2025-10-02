using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Data.Data.Models
{
    public class Tables
    {
        [Key]
        public int TableId { get; set; }

        [Required]
        public int TableNumber { get; set; }

        [Required]
        public int CapacityOfTheTable { get; set; }

        [Required]
        [MaxLength(100)]
        public string StatusOfTheTable { get; set; }
        public List<CustomerOrders> Tables1 { get; set; } = new List<CustomerOrders>();

    }
}
