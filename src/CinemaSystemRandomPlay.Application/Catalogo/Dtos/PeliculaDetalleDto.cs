namespace CinemaSystemRandomPlay.Application.Catalogo.Dtos;

public record PeliculaDetalleDto(
    Guid Id,
    string Titulo,
    int DuracionMinutos,
    string Clasificacion,
    string Sinopsis,
    string? ImagenUrl,
    bool SinFuncionesDisponibles,
    IReadOnlyList<string> Generos);
