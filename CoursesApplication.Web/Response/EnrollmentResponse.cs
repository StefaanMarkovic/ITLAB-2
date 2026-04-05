namespace CoursesApplication.Web.Response;

public record EnrollmentResponse
(
    Guid Id,
    string UserId,
    string FullName,
    DateTime EnrolledAt
    );