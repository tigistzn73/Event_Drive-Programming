namespace MyApp.API.DTOs
{
    public class AssignDeliveryDto
    {
        public int OrderId { get; set; }
        public int RiderId { get; set; }
        public string Address { get; set; }
    }

    public class DeliveryDto
    {
        public int OrderId { get; set; }

        public string CustomerName { get; set; }
        public string Address { get; set; }

        public string RiderName { get; set; }

        public string Status { get; set; }

        public DateTime? PickedUpAt { get; set; }
    }

}
