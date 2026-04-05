using CoursesApplication.Domain.Enums;
using CoursesApplication.Domain.Models;

namespace CoursesApplication.Web.Response;

public record CourseWithEnrollmentsResponse
(
    Guid Id,
    string Title,
    string Description,
    int Ects,
    Category Category,
    Guid SemesterId,
    string SemesterName,
    List<EnrollmentResponse> Enrollments
    );