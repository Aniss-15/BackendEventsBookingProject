using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace GestionEvents.Models
{
    public class User
    {
        [Key]
        public int id { get; set; }
        
        [MaxLength(100)]
        public string Firstname { get; set; }
        
        [MaxLength(100)]
        public string LastName { get; set; }
        [Required]
        public string Email { get; set; }
       
        [Range(0, 99999999, ErrorMessage = "NumCIN cannot exceed 8 digits.")]
        public long? NumCIN { get; set;  }
        [Required]
        public string Password { get; set; }
       
        public string Roles { get; set; }
  
        public string Token { get; set; }

        public ICollection<Reservation> Reservations { get; set; }


    }
}
