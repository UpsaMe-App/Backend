using AutoMapper;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Domain.ValueObjects;

namespace UpsaMe.UpsaMe.Api.Mapping;

// ---------- DTOs expuestos por la API ----------

public record CareerDto(Guid Id, string Name, string Slug);

public record SkillDto(string SubjectName, decimal Average);

public record UserDto(
    Guid Id,
    string FullName,
    string Email,
    CareerDto? Career,
    string Semester,
    string? Phone,
    string? PhotoUrl,
    decimal AverageRating,
    IEnumerable<SkillDto> Skills
);

public record PostListItemDto(
    Guid Id,
    string Author,
    string? Career,
    string SemesterSnapshot,
    string Subject,
    string Topic,
    string Teacher,
    DateTime CreatedAt
);

public record PostDto(
    Guid Id,
    Guid AuthorId,
    UserMiniDto Author,
    CareerDto? Career,
    string SemesterSnapshot,
    string Subject,
    string Topic,
    string Teacher,
    string State,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? ClosedAt
);

public record UserMiniDto(Guid Id, string FullName, string Email);

public record ContactRequestDto(
    Guid Id,
    Guid PostId,
    Guid HelperId,
    string HelperName,
    string State,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record ThreadDto(
    Guid Id,
    Guid PostId,
    bool IsClosed,
    DateTime OpenedAt,
    DateTime? ClosedAt,
    IEnumerable<MessageDto> Messages
);

public record MessageDto(
    Guid Id,
    Guid SenderId,
    string Body,
    DateTime SentAt,
    DateTime? SeenAt
);

public record NotificationDto(
    Guid Id,
    string Type,
    string PayloadJson,
    bool IsRead,
    DateTime CreatedAt
);

public record RatingDto(
    Guid Id,
    Guid RaterId,
    Guid TargetUserId,
    int Stars,
    string? Comment,
    DateTime CreatedAt
);

// ---------- Perfil de AutoMapper ----------

public class ApiProfiles : Profile
{
    public ApiProfiles()
    {
        // Email (ValueObject) -> string
        CreateMap<Email, string>().ConvertUsing(e => e.Value);

        // Career
        CreateMap<Career, CareerDto>();

        // Skill
        CreateMap<Skill, SkillDto>();

        // User (versión completa)
        CreateMap<User, UserDto>()
            .ForMember(d => d.Email, c => c.MapFrom(s => s.InstitutionalEmail.Value))
            .ForMember(d => d.Career, c => c.MapFrom(s => s.Career))
            .ForMember(d => d.Skills, c => c.MapFrom(s => s.Skills));

        // User (mini)
        CreateMap<User, UserMiniDto>()
            .ForMember(d => d.Email, c => c.MapFrom(s => s.InstitutionalEmail.Value));

        // Post → listado (Home / Search)
        CreateMap<Post, PostListItemDto>()
            .ForMember(d => d.Author, c => c.MapFrom(s => s.Author.FullName))
            .ForMember(d => d.Career, c => c.MapFrom(s => s.Career != null ? s.Career.Name : null));

        // Post → detalle
        CreateMap<Post, PostDto>()
            .ForMember(d => d.Author, c => c.MapFrom(s => s.Author))
            .ForMember(d => d.Career, c => c.MapFrom(s => s.Career))
            .ForMember(d => d.State, c => c.MapFrom(s => s.State.ToString()));

        // ContactRequest
        CreateMap<ContactRequest, ContactRequestDto>()
            .ForMember(d => d.HelperName, c => c.MapFrom(s => s.Helper.FullName))
            .ForMember(d => d.State, c => c.MapFrom(s => s.State.ToString()));

        // ChatThread + ChatMessage
        CreateMap<ChatMessage, MessageDto>();
        CreateMap<ChatThread, ThreadDto>()
            .ForMember(d => d.Messages, c => c.MapFrom(s => s.Messages.OrderBy(m => m.SentAt)));

        // Notification
        CreateMap<Notification, NotificationDto>()
            .ForMember(d => d.Type, c => c.MapFrom(s => s.Type.ToString()));

        // Rating
        CreateMap<Rating, RatingDto>();
    }
}
