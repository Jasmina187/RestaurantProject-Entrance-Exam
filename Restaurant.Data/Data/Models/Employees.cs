using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Data.Data.Models
{
    public class Employees
    {
        [Key]
        public int EmployeesId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; }

        [Required]
        [MaxLength(100)]
        public string Position { get; set; }

        [Required]
        [Phone(ErrorMessage = "Невалиден телефонен номер,въведете отново.")]
        public string PhoneNumber { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Невалиден имейл адрес,въведете отново.")]
        public string Email { get; set; }

        public List<CustomerOrders> Employees1 { get; set; } = new List<CustomerOrders>();

    }
}
