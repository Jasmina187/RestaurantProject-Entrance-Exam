using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Data.Data.Models
{
    public class Dish
    {
        [Key]
        public int DishId { get; set; }

        [Required]
        [MaxLength(100)]
        public string NameOfTheDish { get; set; }

        [Required]
        [MaxLength(200)]
        public string DescriptionOfTheDish { get; set; }

        [Required]
        public decimal PriceOfTheDish { get; set; }

        [Required]
        [MaxLength(100)]
        public string CategoryOfTheDish { get; set; }
        List<Menu> Dish1 { get; set; } = new List<Menu>();



    }
}
