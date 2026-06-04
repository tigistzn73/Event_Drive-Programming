namespace MyApp.API.DTOs
{
    public class CreatePaymentDto
    {
        public int OrderId { get; set; }

        public decimal Amount { get; set; }
        public string Method { get; set; } // Cash, Card
    }

    public class PaymentDto
    {
        public int OrderId { get; set; }
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Method { get; set; }

        public string Status { get; set; }
        public DateTime PaymentDate { get; set; }
    }







}
