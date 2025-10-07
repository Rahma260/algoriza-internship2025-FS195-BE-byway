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

    namespace API.DTOs
    {
        namespace API.DTOs
        {
            public class InstructorCreateDto
            {
                [Required, MaxLength(50)]
                public string Name { get; set; }

                [MinLength(100)]
                public string Description { get; set; }

                [Required] 
                public IFormFile Image { get; set; }

                [Required]
                public JobTitle JobTitle { get; set; }

                [Range(1, 5)]
                public decimal Rate { get; set; }
            }

            public class InstructorUpdateDto 
            {
                public int Id { get; set; }

                [Required, MaxLength(50)]
                public string Name { get; set; }

                [MinLength(100)]
                public string Description { get; set; }

                public IFormFile? Image { get; set; }  

                [Required]
                public JobTitle JobTitle { get; set; }

                [Range(1, 5)]
                public decimal Rate { get; set; }
            }

            public class InstructorReadDto
            {
                public int Id { get; set; }
                public string Name { get; set; }
                public string JobTitle { get; set; }
                public decimal Rate { get; set; }
                public string ImageUrl { get; set; }
                public string Description { get; set; }
            }
        }
    }

    }

