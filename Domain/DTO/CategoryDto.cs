using Domain.DTO.API.DTOs;
using Domain.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO
{
    
    public class CategoryCreateDto
    {
        [Required, MaxLength(50)]
        public string Name { get; set; }

        [Required]
        public IFormFile Image { get; set; }
    }

    public class CategoryUpdateDto : CategoryCreateDto
    {
        public int Id { get; set; }
    }

    public class CategoryReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; } 
    }
    

}
