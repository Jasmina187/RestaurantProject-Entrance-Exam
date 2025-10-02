using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Data.Data.Models
{
    public class Customers
    {
        [Key]
        public int CustomerId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; }

        [Required]
        [Phone(ErrorMessage = "Невалиден телефонен номер,въведете отново.")]
        public string PhoneNumber { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Невалиден имейл адрес,въведете отново.")]
        public string Email { get; set; }
        public List<CustomerOrders> Customers1 { get; set; } = new List<CustomerOrders>();
        public List<CustomerFavorites> Customers2 { get; set; } = new List<CustomerFavorites>();

    }
}
