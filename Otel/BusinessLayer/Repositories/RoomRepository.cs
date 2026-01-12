using Microsoft.EntityFrameworkCore;
using Otel.Data;
using Otel.Data.Abstract;
using Otel.Data.Entities;
using System.Linq.Expressions;

namespace Otel.BusinessLayer.Repositories
{
    public class RoomRepository : Repository<Room>, IRoomRepository
    {
        public RoomRepository(MyContext myContext) : base(myContext)
        {
        }

        public async Task<Room> CreateAsync(Room room)
        {
            return await CreateAsync(room);
        }

        public async Task<List<Room>> GetAllRoomAsync()
        {
            return await GetAll().ToListAsync();
        }
    }
}
