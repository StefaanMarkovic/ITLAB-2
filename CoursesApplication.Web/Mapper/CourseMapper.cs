using CoursesApplication.Service.Interface;
using CoursesApplication.Web.Extensions;
using CoursesApplication.Web.Request;
using CoursesApplication.Web.Response;

namespace CoursesApplication.Web.Mapper;

public class CourseMapper
{
    private readonly ICourseService _courseService;

    public CourseMapper(ICourseService courseService)
    {
        _courseService = courseService;
    }

    public async Task<CourseResponse> GetByIdAsync(Guid id)
    {
        var course = await _courseService.GetByIdNotNullAsync(id);
        return course.ToResponse();
    }

    public async Task<List<CourseResponse>> GetAllAsync(string? category)
    {
        var courses = await _courseService.GetAllAsync(category);
        return courses.ToResponse();
    }

    public async Task<PaginatedResponse<CourseWithEnrollmentsResponse>> GetPagedAsync(int pageNumber, int pageSize)
    {
        var result = await _courseService.GetPagedAsync(pageNumber, pageSize);
        return result.ToResponse();
    }

    public async Task<CourseResponse> CreateAsync(CreateOrUpdateCourseRequest request)
    {
        var course = await _courseService.CreateAsync(request.ToDto());
        return course.ToResponse();
    }

    public async Task<CourseResponse> UpdateAsync(Guid id, CreateOrUpdateCourseRequest request)
    {
        var course = await _courseService.UpdateAsync(id, request.ToDto());
        return course.ToResponse();
    }

    public async Task<CourseResponse> DeleteAsync(Guid id)
    {
        var course = await _courseService.DeleteAsync(id);
        return course.ToResponse();
    }
}