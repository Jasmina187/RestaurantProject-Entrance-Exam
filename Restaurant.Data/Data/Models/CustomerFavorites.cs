using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Data.Data.Models
{
    [PrimaryKey("CustomerId", "DishId")]
    public class CustomerFavorites
    {
        [ForeignKey("Customers")]
        public int CustomerId { get; set; }
        public Customers Customers { get; set; }

        [ForeignKey("Dish")]
        public int DishId { get; set; }
        public Dish Dish { get; set; }
    }
}
