using CoursesApplication.Domain.Dto;
using CoursesApplication.Domain.Models;
using CoursesApplication.Web.Request;
using CoursesApplication.Web.Response;
using CoursesApplication.Domain.Common;
namespace CoursesApplication.Web.Extensions;

public static class CourseMappingExtensions
{
    public static CourseResponse ToResponse(this Course course)
    {
        return new CourseResponse(
            course.Id,
            course.Title,
            course.Description,
            course.Ects,
            course.Category,
            course.SemesterId,
            course.Semester.Name
        );
    }

    public static CourseWithEnrollmentsResponse ToWithEnrollmentsResponse(this Course course)
    {
        return new CourseWithEnrollmentsResponse(
            course.Id,
            course.Title,
            course.Description,
            course.Ects,
            course.Category,
            course.SemesterId,
            course.Semester.Name,
            course.Enrollments.ToResponse()
                );
    }

    public static List<CourseResponse> ToResponse(this IEnumerable<Course> courses)
    {
        return courses.Select(x => x.ToResponse()).ToList();
    }

    public static CourseDto ToDto(this CreateOrUpdateCourseRequest request)
    {
        return new CourseDto
        {
            Title = request.Title,
            Description = request.Description,
            Ects = Convert.ToInt32(request.Ects),
            Category = request.Category,
            SemesterId = request.SemesterId,
        };
    }
    public static PaginatedResponse<CourseWithEnrollmentsResponse> ToResponse(this PaginatedResult<Course> result)
    {
        return result.ToPaginatedResponse(x => x.ToWithEnrollmentsResponse());
    }
}