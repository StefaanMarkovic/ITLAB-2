using CoursesApplication.Domain.Models;
using CoursesApplication.Web.Response;

namespace CoursesApplication.Web.Extensions;

public static class EnrollmentMappingExtensions
{
    public static EnrollmentResponse ToResponse(this Enrollment enrollment)
    {
        return new EnrollmentResponse(
            enrollment.Id,
            enrollment.UserId,
            $"{enrollment.User.FirstName} {enrollment.User.LastName}",
            enrollment.EnrolledAt
        );
    }

    public static List<EnrollmentResponse> ToResponse(this IEnumerable<Enrollment> enrollments)
    {
        return enrollments.Select(x => x.ToResponse()).ToList();
    }
}