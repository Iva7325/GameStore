using GameStore.Data;
using GameStore.Data.FakeData;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameStore.WebApi.Controllers;
[Route("api/[controller]")]
[ApiController]
public class FakeDataController(GameStoreDbContext context) : ControllerBase
{
    private readonly GameStoreDbContext _context = context;

    [HttpPost("seed")]
    public async Task<IActionResult> SeedData(int totalGames = 100_000, int batchSize = 1000)
    {
        var seeder = new GameFakeDataSeeder(_context);
        await seeder.SeedGamesAsync(totalGames, batchSize);
        return Ok("Fake data seeded successfully.");
    }

    [HttpGet]
    public async Task<IActionResult> GetGames()
    {
        var games = await _context.Games
            .ToListAsync();

        return Ok(games);
    }
}
