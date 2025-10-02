namespace LibraryApi.Dtos;

public record UpdateBookDto(
    bool IsRead,
    int? Rating);