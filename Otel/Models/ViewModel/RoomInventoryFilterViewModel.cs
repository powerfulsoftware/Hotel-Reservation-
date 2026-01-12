namespace Otel.Models.ViewModel
{
    public class RoomInventoryFilterViewModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int? RoomTypeId { get; set; }  // seçilen oda tipi (null = tümü)
        public List<RoomInventoryItemViewModel> Items { get; set; } = new();
    }
}
