using GameStore.Data.Entities;
using GameStore.WebApi.DTOs.Interfaces;
using GameStore.WebApi.DTOs.PublisherDTOs;

namespace GameStore.WebApi.DTOs;

public class PublisherMapper : IPublisherMapper
{
    public PublisherDtoWithId MapPublisherToDtoWithId(Publisher publisher)
    {
        return new PublisherDtoWithId
        {
            Id = publisher.Id,
            CompanyName = publisher.CompanyName,
            HomePage = publisher.HomePage ?? string.Empty,
            Description = publisher.Description ?? string.Empty,
        };
    }

    public List<PublisherDtoWithId> MapPublishersToDtosWithId(IEnumerable<Publisher> publishers)
    {
        var publisherDtosWithId = publishers.Select(MapPublisherToDtoWithId).ToList();

        return publisherDtosWithId;
    }

    public Publisher MapRequestToPublisher(PublisherRequest request)
    {
        return new Publisher
        {
            Id = Guid.NewGuid(),
            CompanyName = request.Publisher.CompanyName,
            HomePage = request.Publisher.HomePage,
            Description = request.Publisher.Description,
        };
    }

    public Publisher MapRequestToPublisherWithId(PublisherRequestWithId request)
    {
        return new Publisher
        {
            Id = request.Publisher.Id,
            CompanyName = request.Publisher.CompanyName,
            HomePage = request.Publisher.HomePage,
            Description = request.Publisher.Description,
        };
    }
}
