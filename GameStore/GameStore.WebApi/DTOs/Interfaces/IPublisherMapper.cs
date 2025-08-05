using GameStore.Data.Entities;
using GameStore.WebApi.DTOs.PublisherDTOs;

namespace GameStore.WebApi.DTOs.Interfaces;

public interface IPublisherMapper
{
    PublisherDtoWithId MapPublisherToDtoWithId(Publisher publisher);

    List<PublisherDtoWithId> MapPublishersToDtosWithId(IEnumerable<Publisher> publishers);

    Publisher MapRequestToPublisher(PublisherRequest request);

    Publisher MapRequestToPublisherWithId(PublisherRequestWithId request);
}
