using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GymMangementDAL.Entities.Enums;

namespace GymMangementBLL.ViewModels.TrainerViewModels
{
    public class TrainerDetailsViewModel
    {
        public string Name { get; set; } = null!;
        public Specialties Specialization { get; set; }
        public string Phone { get; set; } = null!;
        public string DateOfBirth { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string Email { get; set; } = null!;
    }
}