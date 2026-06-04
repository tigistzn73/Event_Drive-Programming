using MyApp.API.DTOs;

namespace MyApp.API.Interfaces
{
    public interface IPaymentService
    {

        Task<PaymentDto> CreateAsync(CreatePaymentDto dto);

        Task<PaymentDto> GetByOrderIdAsync(int orderId);

        Task<IEnumerable<PaymentDto>> GetAllAsync();

        Task<IEnumerable<PaymentDto>> GetByStatusAsync(string status);
    }
}
