using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace GestionEvents.Models
{
    public class CreateCheckoutSessionRequest
    {
        [Required]
        public string PriceId { get; set; }

    }
}
