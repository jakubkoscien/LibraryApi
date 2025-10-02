namespace LibraryApi.Dtos;

public record CreateBookDto(
    string Title,
    string Author,
    bool IsRead,
    int? Rating);