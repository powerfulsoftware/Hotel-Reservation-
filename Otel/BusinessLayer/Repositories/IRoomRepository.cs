using Otel.Data.Abstract;
using Otel.Data.Entities;

namespace Otel.BusinessLayer.Repositories
{
    public interface IRoomRepository : IRepository<Room>
    {
        Task<Room> CreateAsync(Room room);
        Task<List<Room>> GetAllRoomAsync();
    }
}
