using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Otel.Data.Entities;
using System;
using System.Linq;

namespace Otel.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<MyContext>();
            var userManager = services.GetRequiredService<UserManager<AppUser>>();
            var roleManager = services.GetRequiredService<RoleManager<AppRole>>();

            // 1) Roller
            foreach (var role in new[] { "Admin", "Resepsiyon", "Müşteri" })
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new AppRole { Name = role });

            // 2) Admin
            const string adminUser = "admin", adminMail = "admin@otel.com", adminPass = "Admin123!";
            if (await userManager.FindByNameAsync(adminUser) is null)
            {
                var u = new AppUser
                {
                    UserName = adminUser,
                    Email = adminMail,
                    EmailConfirmed = true,
                    Adi = "Sistem",
                    Soyadi = "Yöneticisi",
                    IsActive = true,
                    TC = "00000000000"
                };
                var res = await userManager.CreateAsync(u, adminPass);
                if (!res.Succeeded)
                    throw new Exception(string.Join(" | ", res.Errors.Select(e => e.Description)));
                await userManager.AddToRoleAsync(u, "Admin");
            }

            // 3) RoomType
            if (!await context.RoomType.AnyAsync())
            {
                await context.RoomType.AddRangeAsync(
                    new RoomType { Adi = "Standart Oda" },
                    new RoomType { Adi = "Deluxe Oda" },
                    new RoomType { Adi = "Aile Odası" }
                );
                await context.SaveChangesAsync(); // Id'ler üretildi
            }

            // 4) Room
            if (!await context.Room.AnyAsync())
            {
                var standart = await context.RoomType.SingleAsync(x => x.Adi == "Standart Oda");
                var deluxe = await context.RoomType.SingleAsync(x => x.Adi == "Deluxe Oda");
                var aile = await context.RoomType.SingleAsync(x => x.Adi == "Aile Odası");

                await context.Room.AddRangeAsync(
                    new Room { OdaNumarasi = "101", RoomTypeId = standart.Id },
                    new Room { OdaNumarasi = "102", RoomTypeId = standart.Id },
                    new Room { OdaNumarasi = "201", RoomTypeId = deluxe.Id },
                    new Room { OdaNumarasi = "301", RoomTypeId = aile.Id }
                );
                await context.SaveChangesAsync(); // Room Id'leri üretildi
            }

            // 5) RoomPricing
            if (!await context.RoomPricing.AnyAsync())
            {
                var room101 = await context.Room.SingleAsync(r => r.OdaNumarasi == "101");
                var room201 = await context.Room.SingleAsync(r => r.OdaNumarasi == "201");

                await context.RoomPricing.AddRangeAsync(
                    new RoomPricing { RoomId = room101.Id, Title = "Bebek", Age1 = 0, Age2 = 2, Pricing = 0m },
                    new RoomPricing { RoomId = room101.Id, Title = "Çocuk", Age1 = 3, Age2 = 12, Pricing = 250m },
                    new RoomPricing { RoomId = room101.Id, Title = "Yetişkin", Age1 = 13, Age2 = 200, Pricing = 500m },

                    new RoomPricing { RoomId = room201.Id, Title = "Bebek", Age1 = 0, Age2 = 2, Pricing = 0m },
                    new RoomPricing { RoomId = room201.Id, Title = "Çocuk", Age1 = 3, Age2 = 12, Pricing = 300m },
                    new RoomPricing { RoomId = room201.Id, Title = "Yetişkin", Age1 = 13, Age2 = 200, Pricing = 600m }
                );
                await context.SaveChangesAsync(); // Pricing Id'leri üretildi
            }

            // 6) Guest
            if (!await context.Guest.AnyAsync())
            {
                await context.Guest.AddRangeAsync(
                    new Guest { Adi = "Ali", Soyadi = "Yılmaz", TC = "11111111111", Telefon = "055511122**", Age = 35 },
                    new Guest { Adi = "Ayşe", Soyadi = "Demir", TC = "22222222222", Telefon = "055566677**", Age = 30 },
                    new Guest { Adi = "Mehmet", Soyadi = "Kaya", TC = "33333333333", Telefon = "055599900**", Age = 10 }
                );
                await context.SaveChangesAsync(); // Guest Id'leri üretildi
            }

            // 7) Booking
            if (!await context.Booking.AnyAsync())
            {
                var room101 = await context.Room.SingleAsync(r => r.OdaNumarasi == "101");
                await context.Booking.AddAsync(new Booking
                {
                    RoomId = room101.Id,
                    StartDate = new DateTime(2025, 6, 10),
                    EndDate = new DateTime(2025, 6, 15),
                    TotalPrice = 0m, // Aşağıda BookingGuest eklenirken güncellenecek
                });
                await context.SaveChangesAsync(); // Booking Id üretildi
            }

            // 8) BookingGuest + Fiyat Hesaplama
            if (!await context.BookingGuest.AnyAsync())
            {
                // Rezervasyonu ve odasını çek
                var booking = await context.Booking
                    .Include(b => b.Room)
                    .FirstAsync();

                var ali = await context.Guest.SingleAsync(g => g.Adi == "Ali" && g.Soyadi == "Yılmaz");
                var ayse = await context.Guest.SingleAsync(g => g.Adi == "Ayşe" && g.Soyadi == "Demir");

                // Gece sayısı (örnek: 10–15 => 5 gece)
                var nightsDouble = (booking.EndDate - booking.StartDate).TotalDays;
                var nights = (int)Math.Max(1, nightsDouble);

                // İlgili odanın fiyatlandırmaları
                var pricingList = await context.RoomPricing
                    .Where(rp => rp.RoomId == booking.RoomId)
                    .ToListAsync();

                decimal total = 0m;

                decimal GetPriceForGuest(Guest g)
                {
                    var range = pricingList
                        .FirstOrDefault(p => g.Age >= p.Age1 && g.Age <= p.Age2);

                    var perNight = range?.Pricing ?? 0m;
                    return perNight * nights;
                }

                var aliPrice = GetPriceForGuest(ali);
                var aysePrice = GetPriceForGuest(ayse);

                await context.BookingGuest.AddRangeAsync(
                    new BookingGuest { BookingId = booking.Id, GuestId = ali.Id, Price = aliPrice },
                    new BookingGuest { BookingId = booking.Id, GuestId = ayse.Id, Price = aysePrice }
                );

                total = aliPrice + aysePrice;

                booking.TotalPrice = total;

                await context.SaveChangesAsync();
            }
        }
    }

}
