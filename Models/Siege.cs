using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace GestionEvents.Models
{
    public class Siege
    {
        [Key]
        public int idSiege { get; set; }
        [NotMapped]
        public List<int> numeroSiege { get; set; }

        public string numeroS
        {
            get => JsonSerializer.Serialize(numeroSiege);
            set => numeroSiege = string.IsNullOrEmpty(value) ? new List<int>() : JsonSerializer.Deserialize<List<int>>(value);
        }
      
        public int? IdZone{ get; set; }

       
        public Zone Zone { get; set; }

    }
}
