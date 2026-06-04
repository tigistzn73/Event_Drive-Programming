namespace MyApp.API.DTOs
{
    public class KitchenDashboardDto
    {
        public int IncomingOrders { get; set; }
        public int Preparing { get; set; }
        public int Ready { get; set; }
        public int CompletedToday { get; set; }
    }
    public class DeliveryDashboardDto
    {
        public int Assigned { get; set; }
        public int PickedUp { get; set; }
        public int OnTheWay { get; set; }
        public int DeliveredToday { get; set; }
    }
}
