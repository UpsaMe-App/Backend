using FluentValidation;
using UpsaMe.UpsaMe.Api.Requests;
using UpsaMe.UpsaMe.Application.Abstractions;

namespace UpsaMe.UpsaMe.Api.Validation.Posts;           

public class CreatePostValidator : AbstractValidator<CreatePostRequest>
{
    public CreatePostValidator(IProfanityService? profanity = null)
    {
        // ===== Validaciones básicas =====
        RuleFor(x => x.Subject)
            .NotEmpty().WithMessage("La materia es requerida.")
            .MinimumLength(2)
            .MaximumLength(120);

        RuleFor(x => x.Topic)
            .NotEmpty().WithMessage("El tema es requerido.")
            .MinimumLength(2)
            .MaximumLength(240);

        RuleFor(x => x.Teacher)
            .NotEmpty().WithMessage("El nombre del docente es requerido.")
            .MinimumLength(2)
            .MaximumLength(120);

        // ===== Validación de lenguaje ofensivo (solo si hay servicio activo) =====
        if (profanity is not null)
        {
            RuleFor(x => x.Subject)
                .Must(s => !profanity.HasProfanity(s ?? string.Empty))
                .WithMessage("El campo 'Materia' contiene lenguaje inapropiado.");

            RuleFor(x => x.Topic)
                .Must(t => !profanity.HasProfanity(t ?? string.Empty))
                .WithMessage("El campo 'Tema' contiene lenguaje inapropiado.");

            RuleFor(x => x.Teacher)
                .Must(t => !profanity.HasProfanity(t ?? string.Empty))
                .WithMessage("El campo 'Docente' contiene lenguaje inapropiado.");
        }
    }
}
