using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace GymMangementBLL.ViewModels.MemberViewModels
{
    public class HealthRecordViewModel
    {
        [Required(ErrorMessage = "Height is Required")]
        [Range(0.1, 300, ErrorMessage = "Height Must Be Between 0.1 and 300")]
        public decimal Height { get; set; }
        [Required(ErrorMessage = "Weight is Required")]
        [Range(0.1, 500, ErrorMessage = "Weight Must Be Between 0.1 and 500")]
        public decimal Width { get; set; }

        [Required(ErrorMessage = "BloodType is Required")]
        [StringLength(3, ErrorMessage = "Blood Type Muse Be 3 Char Or Less")]
        public string BloodType { get; set; } = null!;
        public string? Note { get; set; }
    }
}