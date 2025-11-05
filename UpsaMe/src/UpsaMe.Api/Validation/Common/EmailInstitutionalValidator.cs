using System.Text.RegularExpressions;
using FluentValidation;

namespace UpsaMe.UpsaMe.Api.Validation.Common;

public class EmailInstitutionalValidator : AbstractValidator<string>
{
    private static readonly Regex Pattern = new(
        @"^a(20\d{2})\d{6}@estudiantes\.upsa\.edu\.bo$",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public EmailInstitutionalValidator()
    {
        // Este validator se usa como "child validator" de strings (RuleFor(x => x.Email).SetValidator(...))
        RuleFor(x => x)
            .NotEmpty().WithMessage("El correo institucional es requerido.")
            .Must(v => Pattern.IsMatch(v ?? string.Empty))
            .WithMessage("El correo debe ser del dominio institucional y con formato aYYYYXXXXXX@estudiantes.upsa.edu.bo.");
    }
}