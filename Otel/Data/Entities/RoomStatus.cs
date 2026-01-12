namespace Otel.Data.Entities
{
    public enum RoomStatus
    {
        Available = 0,   // Müsait
        Occupied = 1,    // Konaklama var
        Dirty = 2,       // Çıkış yapılmış, temizlik bekliyor
        Cleaning = 3,    // Temizlik yapılıyor 
        OutOfService = 4 // Arızalı / kullanım dışı
    }
}
