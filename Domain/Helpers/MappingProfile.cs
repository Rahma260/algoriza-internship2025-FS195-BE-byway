using AutoMapper;
using Domain.DTO;
using Domain.DTO.API.DTOs;
using Domain.DTO.API.DTOs.API.DTOs;
using Domain.DTOs;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Helpers
{
    public class MappingProfile : Profile
    {
        public MappingProfile() 
        {
            //instructor mappings
            CreateMap<InstructorCreateDto, Instructor>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.ImageUrl, opt => opt.Ignore())
            .ForMember(dest => dest.ImagePublicId, opt => opt.Ignore())
            .ForMember(dest => dest.Courses, opt => opt.Ignore());

            CreateMap<InstructorUpdateDto, Instructor>()
                .ForMember(dest => dest.ImageUrl, opt => opt.Ignore())
                .ForMember(dest => dest.ImagePublicId, opt => opt.Ignore())
                .ForMember(dest => dest.Courses, opt => opt.Ignore());

            CreateMap<Instructor, InstructorReadDto>()
                .ForMember(dest => dest.JobTitle, opt => opt.MapFrom(src => src.JobTitle.ToString()));


            // Course mappings
            CreateMap<Course, CourseDto>()
                .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.CategoryId))
                .ForMember(dest => dest.InstructorId, opt => opt.MapFrom(src => src.InstructorId))
                .ForMember(dest => dest.Level, opt => opt.MapFrom(src => src.Level.ToString()))
                .ForMember(dest => dest.Contents, opt => opt.MapFrom(src => src.Contents)).ReverseMap();

            CreateMap<CourseCreateDto, Course>()
                .ForMember(dest => dest.ImageUrl, opt => opt.Ignore())
                .ForMember(dest => dest.Contents, opt => opt.MapFrom(src => src.Contents)).ReverseMap(); 

            CreateMap<CourseUpdateDto, Course>()
                .ForMember(dest => dest.ImageUrl, opt => opt.Ignore())
                .ForMember(dest => dest.Contents, opt => opt.MapFrom(src => src.Contents)).ReverseMap(); 

            CreateMap<CourseContentCreateDto, CourseContent>().ReverseMap();
            CreateMap<CourseContentUpdateDto, CourseContent>().ReverseMap();
            CreateMap<CourseContent, CourseContentDto>().ReverseMap();

            //category mappings
            CreateMap<Category, CategoryReadDto>();          
            CreateMap<CategoryCreateDto, Category>()        
                .ForMember(dest => dest.ImageUrl, opt => opt.Ignore())
                .ForMember(dest => dest.ImagePublicId, opt => opt.Ignore());

            CreateMap<CategoryUpdateDto, Category>()         
                .ForMember(dest => dest.ImageUrl, opt => opt.Ignore())
                .ForMember(dest => dest.ImagePublicId, opt => opt.Ignore());

            CreateMap<CartItem, CartItemDto>()
           .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.Course.Name));

            CreateMap<Cart, CartDto>()
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Courses))
                .ForMember(dest => dest.SubTotal, opt => opt.MapFrom(src => src.Courses.Sum(i => i.Cost)))
                .ForMember(dest => dest.Tax, opt => opt.MapFrom(src => src.Courses.Sum(i => i.Cost) * 0.15m))
                .ForMember(dest => dest.Total, opt => opt.MapFrom(src => src.Courses.Sum(i => i.Cost) * 1.15m));


            //order mappings
            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src =>
                    src.Courses != null ? src.Courses.Sum(c => c.Cost) * 1.15m : 0)) 
                .ForMember(dest => dest.PaymentMethod, opt => opt.MapFrom(src =>
                    src.Payment != null ? src.Payment.Method : Method.Credit))
                .ForMember(dest => dest.Courses, opt => opt.MapFrom(src => src.Courses));

            CreateMap<Course, OrderCourseDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Cost, opt => opt.MapFrom(src => src.Cost));

            CreateMap<CreateOrderDto, Order>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Courses, opt => opt.Ignore()) 
                .ForMember(dest => dest.Payment, opt => opt.Ignore());

            CreateMap<PaymentDto, Payment>()
                .ForMember(dest => dest.Method, opt => opt.MapFrom(src =>
                    src.Method == PaymentMethod.Credit ? Method.Credit : Method.PayPal));

            // Cart mappings
            CreateMap<Cart, CartDto>()
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Courses))
                .ForMember(dest => dest.ItemCount, opt => opt.MapFrom(src =>
                    src.Courses != null ? src.Courses.Count : 0));

            CreateMap<Course, CartItemDto>()
                .ForMember(dest => dest.CourseId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Cost))
                .ForMember(dest => dest.InstructorName, opt => opt.MapFrom(src =>
                    src.Instructor != null ? src.Instructor.Name : "Unknown"));
        }
    }
    }

