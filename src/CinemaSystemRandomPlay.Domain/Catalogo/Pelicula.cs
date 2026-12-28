using CinemaSystemRandomPlay.Domain.Compartido;

namespace CinemaSystemRandomPlay.Domain.Catalogo;

public class Pelicula
{
    public Guid Id { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public int DuracionMinutos { get; private set; }
    public Clasificacion Clasificacion { get; private set; }
    public string Sinopsis { get; private set; } = string.Empty;
    public string? ImagenUrl { get; private set; }
    public bool Activa { get; private set; }
    public IReadOnlyList<Genero> Generos { get; private set; } = [];

    private Pelicula()
    {
    }

    public Pelicula(Guid id, string titulo, int duracionMinutos, Clasificacion clasificacion, string sinopsis, bool activa = true, string? imagenUrl = null, IEnumerable<Genero>? generos = null)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new DomainException("El título de la película no puede estar vacío.");

        if (duracionMinutos <= 0)
            throw new DomainException("La duración de la película debe ser mayor a cero.");

        if (string.IsNullOrWhiteSpace(imagenUrl))
            imagenUrl = null;
        else if (!Uri.TryCreate(imagenUrl, UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            throw new DomainException("La URL de la imagen de la película debe ser una URL absoluta http o https.");

        Id = id;
        Titulo = titulo;
        DuracionMinutos = duracionMinutos;
        Clasificacion = clasificacion;
        Sinopsis = sinopsis ?? string.Empty;
        ImagenUrl = imagenUrl;
        Activa = activa;
        AsignarGeneros(generos ?? []);
    }

    /// <summary>Reemplaza los géneros de la película; los repetidos se guardan una sola vez.</summary>
    public void AsignarGeneros(IEnumerable<Genero> generos)
    {
        var nuevos = generos.Distinct().ToArray();

        if (nuevos.Any(g => !Enum.IsDefined(g)))
            throw new DomainException("El género de la película no es válido.");

        Generos = nuevos;
    }
}
