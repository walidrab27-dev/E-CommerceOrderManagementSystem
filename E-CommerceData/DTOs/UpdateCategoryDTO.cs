using E_CommerceData.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_CommerceData.DTOs
{
    public class UpdateCategoryDTO
    {
        [MaxLength(500)]
        public string Description { get; set; }
    }
}
