using AutoMapper;
using Hangtime.Api.Models;
using Hangtime.Api.DTOs.User;
using Hangtime.Api.DTOs.Plan;
using Hangtime.Api.DTOs.Event;
using Hangtime.Api.DTOs.Invite;

namespace Hangtime.Api.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ==========================================
            // USER MAPPINGS
            // ==========================================

            // Model -> DTO (for responses)
            CreateMap<User, UserDto>();

            // Create DTO -> Model (for POST requests)
            CreateMap<CreateUserDto, User>();

            // Update DTO -> Model (for PUT/PATCH requests)
            // Only map non-null properties
            CreateMap<UpdateUserDto, User>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // ==========================================
            // EVENT MAPPINGS
            // ==========================================

            // Model -> DTO (include related plan name)
            CreateMap<Event, EventDto>()
                .ForMember(dest => dest.PlanName,
                    opt => opt.MapFrom(src => src.Plan != null ? src.Plan.PlanName : null));

            // Create DTO -> Model
            CreateMap<CreateEventDto, Event>();

            // Update DTO -> Model (only non-null properties)
            CreateMap<UpdateEventDto, Event>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // ==========================================
            // INVITE MAPPINGS
            // ==========================================

            // Model -> DTO (include related user and plan names)
            CreateMap<Invite, InviteDto>()
                .ForMember(dest => dest.UserName,
                    opt => opt.MapFrom(src => src.User != null ? src.User.UserName : null))
                .ForMember(dest => dest.PlanName,
                    opt => opt.MapFrom(src => src.Plan != null ? src.Plan.PlanName : null));

            // Create DTO -> Model (InviteStatus defaults to "Invited")
            CreateMap<CreateInviteDto, Invite>()
                .ForMember(dest => dest.InviteStatus, opt => opt.MapFrom(src => "Invited"));

            // Update DTO -> Model
            CreateMap<UpdateInviteDto, Invite>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // ==========================================
            // PLAN MAPPINGS
            // ==========================================

            // Model -> Basic DTO (for list views)
            CreateMap<Plan, PlanDto>()
                .ForMember(dest => dest.OrganizerName,
                    opt => opt.MapFrom(src => src.Organizer != null ? src.Organizer.UserName : null));

            // Model -> Detail DTO (for single plan view with related data)
            CreateMap<Plan, PlanDetailDto>()
                .ForMember(dest => dest.OrganizerName,
                    opt => opt.MapFrom(src => src.Organizer != null ? src.Organizer.UserName : null))
                .ForMember(dest => dest.Events,
                    opt => opt.MapFrom(src => src.Events))
                .ForMember(dest => dest.Invites,
                    opt => opt.MapFrom(src => src.Invites));

            // Create DTO -> Model (CreateDate is set automatically)
            CreateMap<CreatePlanDto, Plan>()
                .ForMember(dest => dest.CreateDate, opt => opt.MapFrom(src => DateTime.UtcNow));

            // Update DTO -> Model (only non-null properties, CreateDate & OrganizerId can't change)
            CreateMap<UpdatePlanDto, Plan>()
                .ForMember(dest => dest.CreateDate, opt => opt.Ignore())
                .ForMember(dest => dest.OrganizerId, opt => opt.Ignore())
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}