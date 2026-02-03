using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace GestionEvents.Models
{
    public class Evenements
    {
        [Key]
        public int IdEvent { get; set; }
        
        public string Nomevnt { get; set; }
        public string typeSport { get; set; }
        public DateTime DateEvent { get; set; }
        public string Image { get; set; }

        public List<Lieu>Lieux { get; set; }


    }
}
