using Microsoft.EntityFrameworkCore;
using Player.Migrations;
using Player.Models;
using Player.Repository;

namespace Player.Services
{
    public class PlayerRepo : IPlayerRepo
    {
        private readonly AppDbContext _context;

        public PlayerRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PlayerDetail> AddPlayerAsync(PlayerDetail player)
        {
            _context.Players.Add(player);
            await _context.SaveChangesAsync();
            return player;
        }

        public async Task<IEnumerable<PlayerDetail>> GetPlayersAsync()
        {
            return await _context.Players.ToListAsync();
        }
    }
}
