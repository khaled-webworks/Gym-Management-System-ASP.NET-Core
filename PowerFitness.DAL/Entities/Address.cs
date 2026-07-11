using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.DAL.Entities
{
    public class Address
    {
        public int BuildingNumber { get; set; }
        [Required, MaxLength(30)]
        public string City { get; set; } = null!;
        [Required, MaxLength(30)]
        public string Street { get; set; } = null!;
    }
}
