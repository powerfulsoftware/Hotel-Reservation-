namespace Otel.Models.ViewModel
{
    public class RoomInventoryItemViewModel
    {
        public DateTime Date { get; set; }

        public int RoomTypeId { get; set; }
        public string RoomTypeName { get; set; } = "";

        public int TotalRooms { get; set; }      // Bu tipte toplam oda sayısı
        public int SoldRooms { get; set; }       // Bu tarih için dolu oda sayısı
        public int AvailableRooms { get; set; }  // Müsait oda sayısı => Total - Sold
    }
}
