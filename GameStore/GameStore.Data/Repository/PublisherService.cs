using GameStore.Data.Entities;
using GameStore.Data.Helper;
using GameStore.Data.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GameStore.Data.Repository;
public class PublisherService(GameStoreDbContext context, ILogger<PublisherService> logger) : IPublisherService
{
    private readonly GameStoreDbContext _context = context;
    private readonly ILogger<PublisherService> _logger = logger;

    public async Task<IEnumerable<Publisher>> GetAllPublishersAsync(CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(GetAllPublishersAsync)} started");

        var publishers = await _context.Publishers
            .AsNoTracking()
            .Include(p => p.Games)
            .OrderBy(p => p.CompanyName)
            .ToListAsync(token);

        _logger.LogServiceInfo($"{nameof(GetAllPublishersAsync)} completed, Retrieved {publishers.Count} publishers from repository");
        return publishers;
    }

    public async Task<Publisher?> GetPublisherByIdAsync(Guid id, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(GetPublisherByIdAsync)} started");

        var publisher = await _context.Publishers
            .AsNoTracking()
            .Include(p => p.Games)
            .FirstOrDefaultAsync(p => p.Id == id, token);
        _logger.LogServiceInfo($"{nameof(GetPublisherByIdAsync)} completed, Retrieved publisher with ID {id} from repository");

        return publisher;
    }

    public async Task<Publisher> CreatePublisherAsync(Publisher publisher, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(CreatePublisherAsync)} started");

        await _context.Publishers.AddAsync(publisher, token);
        await _context.SaveChangesAsync(token);

        _logger.LogServiceInfo($"{nameof(CreatePublisherAsync)} completed, Created publisher with ID {publisher.Id}");

        return publisher;
    }

    public async Task<Publisher?> GetPublisherByCompanyNameAsync(string companyName, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(GetPublisherByCompanyNameAsync)} started");

        var publisher = await _context.Publishers
            .AsNoTracking()
            .Include(p => p.Games)
            .FirstOrDefaultAsync(p => string.Equals(p.CompanyName, companyName), token);

        _logger.LogServiceInfo($"{nameof(GetPublisherByCompanyNameAsync)} completed, Retrieved publisher with company name {companyName} from repository");
        return publisher;
    }

    public async Task<Publisher> UpdatePublisherByIdAsync(Publisher publisher, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(UpdatePublisherByIdAsync)} started");

        _context.Publishers.Update(publisher);
        await _context.SaveChangesAsync(token);

        _logger.LogServiceInfo($"{nameof(UpdatePublisherByIdAsync)} completed, Updated publisher with ID {publisher.Id}");
        return publisher;
    }

    public async Task DeletePublisherByIdAsync(Guid id, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(DeletePublisherByIdAsync)} started");

        var publisher = await GetPublisherByIdAsync(id, token);

        if (publisher is not null)
        {
            _context.Publishers.Remove(publisher);
            await _context.SaveChangesAsync(token);

            _logger.LogServiceInfo($"{nameof(DeletePublisherByIdAsync)} completed, Deleted publisher with ID {id}");
        }
        else
        {
            _logger.LogServiceWarning($"{nameof(DeletePublisherByIdAsync)} failed, Publisher with ID {id} not found");
        }
    }
}