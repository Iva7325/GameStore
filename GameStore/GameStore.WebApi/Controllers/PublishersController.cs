using GameStore.Data.Repository.Interfaces;
using GameStore.WebApi.DTOs.Interfaces;
using GameStore.WebApi.DTOs.PublisherDTOs;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.WebApi.Controllers;
[Route("[controller]")]
[ApiController]
public class PublishersController(IPublisherService publisherService,
    IPublisherMapper publisherMapper,
    IGameService gameService) : ControllerBase
{
    private readonly IPublisherService _publisherService = publisherService;
    private readonly IPublisherMapper _publisherMapper = publisherMapper;
    private readonly IGameService _gameService = gameService;

    [HttpGet]
    public async Task<IActionResult> GetAllPublishersAsync(CancellationToken token = default)
    {
        var publishers = await _publisherService.GetAllPublishersAsync(token);
        return Ok(_publisherMapper.MapPublishersToDtosWithId(publishers));
    }

    [HttpGet("{id:Guid}", Name = "GetPublisherById")]
    public async Task<IActionResult> GetPublisherByIdAsync(Guid id, CancellationToken token = default)
    {
        var publisher = await _publisherService.GetPublisherByIdAsync(id, token);
        return publisher == null ? NotFound() : Ok(_publisherMapper.MapPublisherToDtoWithId(publisher));
    }

    [HttpPost]
    public async Task<IActionResult> CreatePublisherAsync([FromBody] PublisherRequest request, CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(request.Publisher.CompanyName))
        {
            return BadRequest(new { message = "Company name is required." });
        }

        if (string.IsNullOrWhiteSpace(request.Publisher.HomePage))
        {
            return BadRequest(new { message = "Home page is required." });
        }

        if (string.IsNullOrWhiteSpace(request.Publisher.Description))
        {
            return BadRequest(new { message = "Description is required." });
        }

        var existingPublisher = await _publisherService.GetPublisherByCompanyNameAsync(request.Publisher.CompanyName, token);
        if (existingPublisher is not null)
        {
            return Conflict(new { message = $"Publisher with company name '{request.Publisher.CompanyName}' already exists." });
        }

        var newPublisher = _publisherMapper.MapRequestToPublisher(request);
        var savedPublisher = await _publisherService.CreatePublisherAsync(newPublisher, token);
        return CreatedAtAction(
            "GetPublisherById",
            new { id = savedPublisher.Id },
            _publisherMapper.MapPublisherToDtoWithId(savedPublisher));
    }

    [HttpGet("{companyName}")]
    public async Task<IActionResult> GetPublisherByCompanyNameAsync(string companyName, CancellationToken token = default)
    {
        var publisher = await _publisherService.GetPublisherByCompanyNameAsync(companyName, token);
        return publisher == null ? NotFound() : Ok(_publisherMapper.MapPublisherToDtoWithId(publisher));
    }

    [HttpGet("{companyName}/games")]
    public async Task<IActionResult> GetGamesByPublisherCompanyNameAsync(string companyName, CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(companyName))
        {
            return BadRequest("Company name must be provided.");
        }

        var publisher = await _publisherService.GetPublisherByCompanyNameAsync(companyName, token);
        if (publisher == null)
        {
            return NotFound($"Publisher with company name '{companyName}' not found.");
        }

        var games = await _gameService.GetGamesByPublisherIdAsync(publisher.Id, token);

        return Ok(games);
    }

    [HttpPut]
    public async Task<IActionResult> UpdatePublisherByIdAsync([FromBody] PublisherRequestWithId request, CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(request.Publisher.CompanyName))
        {
            return BadRequest(new { message = "Company name is required." });
        }

        if (string.IsNullOrWhiteSpace(request.Publisher.HomePage))
        {
            return BadRequest(new { message = "Home page is required." });
        }

        if (string.IsNullOrWhiteSpace(request.Publisher.Description))
        {
            return BadRequest(new { message = "Description is required." });
        }

        var existingPublisherById = await _publisherService.GetPublisherByIdAsync(request.Publisher.Id, token);
        if (existingPublisherById is null)
        {
            return NotFound($"Publisher with ID '{request.Publisher.Id}' not found.");
        }

        var existingPublisherByName = await _publisherService.GetPublisherByCompanyNameAsync(request.Publisher.CompanyName, token);

        if (existingPublisherByName is not null && string.Equals(
            existingPublisherByName.CompanyName,
            request.Publisher.CompanyName,
            StringComparison.OrdinalIgnoreCase) &&
            !Equals(existingPublisherById.Id, existingPublisherByName.Id))
        {
            return Conflict(new { message = $"Publisher with company name '{request.Publisher.CompanyName}' already exists." });
        }

        var newPublisher = _publisherMapper.MapRequestToPublisherWithId(request);
        var savedPublisher = await _publisherService.UpdatePublisherByIdAsync(newPublisher, token);

        return Ok(_publisherMapper.MapPublisherToDtoWithId(savedPublisher));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePublisherByIdAsync(Guid id, CancellationToken token = default)
    {
        var publisher = await _publisherService.GetPublisherByIdAsync(id, token);
        if (publisher == null)
        {
            return NotFound($"Publisher with ID '{id}' not found.   ");
        }

        await _publisherService.DeletePublisherByIdAsync(id, token);
        return NoContent();
    }
}
