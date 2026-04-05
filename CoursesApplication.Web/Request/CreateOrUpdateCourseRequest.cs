using CoursesApplication.Domain.Enums;

namespace CoursesApplication.Web.Request;

public record CreateOrUpdateCourseRequest
(
    string Title,
    string Description,
    string Ects,
    Category Category,
    Guid SemesterId
    );