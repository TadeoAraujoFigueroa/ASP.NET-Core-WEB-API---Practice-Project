using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos
{
    public class UpdateStockDto
    {
         public string Symbol {get; set;} = string.Empty;

        [Column (TypeName = "decimal(18,2)")]
        public decimal Purchase {get; set;}

        [Column (TypeName = "decimal(18,2)")]
        public decimal LastDiv {get; set;}
        public string Industry {get; set;} = string.Empty;
        public long MarketCap {get; set;}

        
    }
}