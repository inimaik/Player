using Player.Models;

namespace Player.Repository
{
    public interface IPlayerRepo
    {
        Task<IEnumerable<PlayerDetail>> GetPlayersAsync();
        Task<PlayerDetail> AddPlayerAsync(PlayerDetail Player);
    }
}
