using CoursesApplication.Domain.Dto;
using CoursesApplication.Domain.Enums;
using CoursesApplication.Domain.Models;
using CoursesApplication.Repository.Interface;
using CoursesApplication.Service.Interface;
using Microsoft.EntityFrameworkCore;

namespace CoursesApplication.Service.Implementation;

public class CourseService : ICourseService
{
    
    private readonly IRepository<Course> _courseRepository;

    public CourseService(IRepository<Course> courseRepository)
    {
        _courseRepository = courseRepository;
    }
    
    public async  Task<Course> GetByIdNotNullAsync(Guid id)
    {
        var course = await _courseRepository.Get(
            selector: x => x,
            predicate: x => x.Id == id,
            include: query => query.Include(x => x.Semester)
        );
        if (course == null)
        {
            throw new Exception($"Course with id {id} not found");
        }
        return course;
    }

    public async Task<List<Course>> GetAllAsync(string? category)
    {
        Category? parsedCategory = null;
        if (!string.IsNullOrWhiteSpace(category))
        {
            if (!Enum.TryParse<Category>(category, true, out var enumCategory))
            {
                throw new Exception($"Category {category} is not valid");
            }
            parsedCategory = enumCategory;
        }

        var courses  = await _courseRepository.GetAllAsync(
            selector: x => x,
            predicate: parsedCategory ==null ? null :x => x.Category == parsedCategory,
            include : query => query.Include(x => x.Semester)
        );
        

        return courses.ToList();
    }

    public async Task<Course> CreateAsync(CourseDto dto)
    {
        var course = new Course
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Description = dto.Description,
            Ects =  dto.Ects,
            Category = dto.Category,
            SemesterId = dto.SemesterId,
        };
        return await _courseRepository.InsertAsync(course);
    }

    public async  Task<Course> UpdateAsync(Guid id, CourseDto dto)
    {
        var course = await GetByIdNotNullAsync(id);
        course.Title = dto.Title;
        course.Description = dto.Description;
        course.Ects = dto.Ects;
        course.Category = dto.Category;
        course.SemesterId = dto.SemesterId;
        return await _courseRepository.UpdateAsync(course);
    }

    public async  Task<Course> DeleteAsync(Guid id)
    {
       var course = await GetByIdNotNullAsync(id);
       return await _courseRepository.DeleteAsync(course);
    }

    public async Task<PaginatedResult<Course>> GetPagedAsync(int pageNumber, int pageSize)
    {
        return await _courseRepository.GetAllPagedAsync(
            selector: x => x,
            pageNumber: pageNumber,
            pageSize: pageSize,
            include: query =>
                query.Include(x => x.Semester).
                Include(x => x.Enrollments).
                ThenInclude(x => x.User)
            );
    }
}