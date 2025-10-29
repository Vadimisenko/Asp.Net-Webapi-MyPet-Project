using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos.Stosk
{
    public class CreateStockRequestDto
    {
        [Required]
        [MaxLength(10, ErrorMessage = "Symbol should not be over 10 chars")]
        public string Symbol { get; set; } = string.Empty;
        [Required]
        [MaxLength(20)]
        public string CompanyName { get; set; } = string.Empty;
        [Required]
        [Range(1, 100000000)]
        public decimal Purchase { get; set; }
        [Required]
        [Range(00.1, 1000000)]
        public decimal LastDiv { get; set; }
        [Required]
        [MaxLength(10, ErrorMessage = "Industry should not be over 10 chars")]
        public string Industry { get; set; } = string.Empty;
        [Range(1, 50000000)]
        public long MarketCap { get; set; }
    }
}