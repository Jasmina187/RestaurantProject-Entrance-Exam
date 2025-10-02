using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Data.Data.Models
{
    [PrimaryKey(nameof(DishId), nameof(AllergenId))]
    public class Menu
    {

        [ForeignKey("Dish")]
        public int DishId { get; set; }
        public Dish Dish { get; set; }

        [ForeignKey("Allergens")]
        public int AllergenId { get; set; }
        public Allergens Allergens { get; set; }
        public List<CustomerFavorites> Menu1 { get; set; } = new List<CustomerFavorites>();
    }
}
