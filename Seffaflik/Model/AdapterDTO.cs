using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seffaflik.Model
{
    [Table("Seffaflik")]
    public class AdapterDTO
    {
        [Key]
        public int Id { get; set; }//Primary Key
        public int DagitimId { get; set; }
        
        public string ProfilAboneGrubu { get; set; }
        
        public string  SayacOkumaTipi { get; set; }
        
        public double? Multiplier { get; set; }
        
        public DateTimeOffset? Period { get; set; }
        
        public DateTimeOffset? Time {  get; set; }
    }
}
