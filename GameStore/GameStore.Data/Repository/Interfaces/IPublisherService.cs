using GameStore.Data.Entities;

namespace GameStore.Data.Repository.Interfaces;
public interface IPublisherService
{
    Task<IEnumerable<Publisher>> GetAllPublishersAsync(CancellationToken token = default);

    Task<Publisher> CreatePublisherAsync(Publisher publisher, CancellationToken token = default);

    Task<Publisher?> GetPublisherByIdAsync(Guid id, CancellationToken token = default);

    Task<Publisher?> GetPublisherByCompanyNameAsync(string companyName, CancellationToken token = default);

    Task<Publisher> UpdatePublisherByIdAsync(Publisher publisher, CancellationToken token = default);

    Task DeletePublisherByIdAsync(Guid id, CancellationToken token = default);
}
