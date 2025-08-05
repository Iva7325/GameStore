using GameStore.Data.MongoDb.Services;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;

namespace GameStore.WebApi.Controllers;
[Route("[controller]")]
[ApiController]
public class ShippersController(MongoShipperRepository shipperService) : ControllerBase
{
    private readonly MongoShipperRepository _shipperService = shipperService;

    [HttpGet]
    public async Task<IActionResult> GetAllShippers(CancellationToken token)
    {
        var shippers = await _shipperService.GetAllShippersAsync(token);

        return Ok(shippers.Select(bson => BsonTypeMapper.MapToDotNetValue(bson)));
    }
}
