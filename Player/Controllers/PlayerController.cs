using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Player.Models;
using Player.Repository;

namespace Player.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlayerController : ControllerBase
    {
        private readonly IPlayerRepo _repo;

        public PlayerController(IPlayerRepo repo)
        {
            _repo = repo;
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddPlayer(PlayerDetail player)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var newPlayer = await _repo.AddPlayerAsync(player);
            return Ok(newPlayer);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetPlayers()
        {
            var players = await _repo.GetPlayersAsync();
            return Ok(players);
        }
    }
}

