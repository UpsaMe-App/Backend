namespace UpsaMe.UpsaMe.Application.Abstractions;

/// <summary>
/// Almacén de archivos (p.ej., Azure Blob / S3). La implementación concreta vive en Infrastructure.
/// </summary>
public interface IFileStorage
{
    /// <summary>
    /// Guarda un archivo binario en una ruta lógica. Debe ser idempotente respecto al path.
    /// </summary>
    /// <param name="content">Contenido del archivo</param>
    /// <param name="contentType">MIME type (image/png, application/pdf, ...)</param>
    /// <param name="path">Ruta lógica (ej: "users/{userId}/photos/{guid}.png")</param>
    /// <param name="overwrite">Si true, reemplaza si ya existe</param>
    Task<StoredFileResult> SaveAsync(Stream content, string contentType, string path, bool overwrite = false, CancellationToken ct = default);

    /// <summary>
    /// Elimina el archivo si existe. No falla si no existe.
    /// </summary>
    Task DeleteAsync(string path, CancellationToken ct = default);

    /// <summary>
    /// Devuelve una URL pública o firmada (según implementación) para descargar/ver el archivo.
    /// </summary>
    Task<string> GetUrlAsync(string path, TimeSpan? expiresIn = null, CancellationToken ct = default);
}

/// <summary>Resultado al guardar un archivo.</summary>
public sealed record StoredFileResult(string Path, string Url, string ContentType, long Length);