using Microsoft.AspNetCore.Mvc.Filters;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using SystemForManagingHotel.Data;
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace SystemForManagingHotel.Filters
{
    public class RoomStatusUpdaterFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var dbContext = context.HttpContext.RequestServices.GetService<ApplicationDbContext>();
            if (dbContext != null)
            {
                var todayStr = DateTime.Now.ToString("yyyy-MM-dd");
                
                var activeReservations = await dbContext.Reservations.ToListAsync();
                var activeRoomNames = activeReservations
                    .Where(r => string.Compare(r.CheckinDate, todayStr) <= 0 && string.Compare(r.ReleaseDate, todayStr) >= 0)
                    .Select(r => r.Room)
                    .ToHashSet();

                var rooms = await dbContext.Rooms.ToListAsync();
                bool changed = false;
                
                foreach(var room in rooms)
                {
                    bool isOccupied = activeRoomNames.Contains(room.Name);
                    
                    // Automatically mark room as occupied if there is a reservation for today
                    if (isOccupied && room.Free != false)
                    {
                        room.Free = false;
                        changed = true;
                    }
                    else if (!isOccupied && room.Free == false)
                    {
                        // If it has no active reservation but is marked false, we shouldn't necessarily force it back to true
                        // EXCEPT if the system is EXPECTED to manage it fully. 
                        // To be safe and accurately mirror a dynamic system, we will free it up if there's no reservation.
                        room.Free = true;
                        changed = true;
                    }
                }
                
                if (changed)
                {
                    await dbContext.SaveChangesAsync();
                }
            }

            await next();
        }
    }
}
