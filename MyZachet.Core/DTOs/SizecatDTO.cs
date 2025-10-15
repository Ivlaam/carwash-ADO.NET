using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyZachet.Core.DTOs
{
    public class SizecatDTO //id, sizecat, sizecatcomment
    {
        public int Id {  get; set; }
        public required string Sizecat { get; set; }
        public string? Sizecatcomment { get; set; }

    }
}
