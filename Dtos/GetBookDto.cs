namespace LibraryApi.Dtos;

public record GetBookDto(
    int Id,
    string Title,
    string Author,
    bool IsRead,
    int Rating,
    DateTime? CreateDate);