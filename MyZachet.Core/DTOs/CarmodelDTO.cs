using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyZachet.Core.DTOs
{
    public class CarmodelDTO //id, manufacturer, model, sizecatid
    {
        public int Id { get; set; }
        public required string Manufacturer { get; set; }
        public string? Model { get; set; }
        public required int Sizecatid { get; set; }
        public List<SizecatDTO> Sizecats { get; set; } = new List<SizecatDTO>();
    }
}
