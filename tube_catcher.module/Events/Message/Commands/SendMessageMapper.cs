using AutoMapper;
using tube_catcher.module.DTOs;
using tube_catcher.module.Events.Message.Commands;

namespace tube_catcher.module.Events.Message
{
    public sealed class SendMessageMapper : Profile
    {
        public SendMessageMapper()
        {
            CreateMap<SendMessageRequest, EnvelopeDto>()
                .ConstructUsing(src => new EnvelopeDto(
                    type: src.Format,
                    payload: src.Payload,
                    source: "youtube_dl"
                ));

            CreateMap<EnvelopeDto, SendMessageResponse>()
                .ForMember(dest => dest.MessageSent, opt => opt.MapFrom(src => src.Payload))
                .ForMember(dest => dest.DateSent, opt => opt.MapFrom(src => src.DateCreated));
        }
    }
}
