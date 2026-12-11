namespace WebApiServer.Dtos;

public record StudentD(
    string FirstName,
    string LastName,
    DateTime BirthDate,
    int? CourseId
);