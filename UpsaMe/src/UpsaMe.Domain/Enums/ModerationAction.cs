namespace UpsaMe.UpsaMe.Domain.Enums;

/// <summary>
/// Acciones que un moderador o sistema puede tomar sobre un Post o usuario.
/// </summary>
public enum ModerationAction
{
    Flagged = 0,      // marcado automáticamente por malas palabras
    Reviewed = 1,     // revisado manualmente
    Edited = 2,       // corregido o limpiado
    Hidden = 3,       // ocultado temporalmente
    Deleted = 4,      // eliminado permanentemente
    Restored = 5      // restaurado por un admin
}