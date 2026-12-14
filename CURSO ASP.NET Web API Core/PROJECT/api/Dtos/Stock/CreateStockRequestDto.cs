using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos
{
    public class CreateStockRequestDto
    {
        [Required]
        [MaxLength(10, ErrorMessage = "Symbol cannot exceed 10 characters.")]
        public string Symbol {get; set;} = string.Empty;

        [Column (TypeName = "decimal(18,2)")]

        [Required]
        [Range(0.01, 5000000000)]
        public decimal Purchase {get; set;}

        [Column (TypeName = "decimal(18,2)")]
        [Required]
        [Range(0.001, 100)]
        public decimal LastDiv {get; set;}
        [Required]
        [MaxLength(10, ErrorMessage = "Industry cannot exceed 10 characters.")]
        public string Industry {get; set;} = string.Empty;
        [Required]
        [Range(0.01, 5000000000)]
        public long MarketCap {get; set;}
    }
}