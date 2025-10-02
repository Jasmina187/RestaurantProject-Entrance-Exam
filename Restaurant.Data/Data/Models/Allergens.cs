using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Data.Data.Models
{
    public class Allergens
    {
        [Key]
        public int AllergenId { get; set; }

        [Required]
        [MaxLength(100)]
        public string AllergenName { get; set; }

        public List<Menu> Allergens1 { get; set; } = new List<Menu>();
    }
}
