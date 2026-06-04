
using Microsoft.EntityFrameworkCore;
using MyApp.API.DTOs;
using MyApp.API.Interfaces;
using MyApp.DATA.Context;
using MyApp.DATA.Entities;
namespace MyApp.API.Service
{
    public class PaymentService : IPaymentService
    {

        private readonly AppDbContext _context;

        public PaymentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PaymentDto> CreateAsync(CreatePaymentDto dto)
        {
            var payment = new Payment
            {
                OrderId = dto.OrderId,
                Amount = dto.Amount,
                Method = dto.Method,
                Status = "Success",
                PaymentDate = DateTime.Now
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            return new PaymentDto
            {
                OrderId = dto.OrderId,
                Amount = dto.Amount,
                Method = dto.Method,
                Status = payment.Status,
                PaymentDate = payment.PaymentDate
            };
        }

        public async Task<IEnumerable<PaymentDto>> GetAllAsync()
        {
            return await _context.Payments
                .Select(p => new PaymentDto
                {
                    OrderId = p.OrderId,
                    Amount = p.Amount,
                    Method = p.Method,
                    Status = p.Status,
                    PaymentDate = p.PaymentDate
                }).ToListAsync();
        }

        public async Task<PaymentDto> GetByOrderIdAsync(int orderId)
        {
            var p = await _context.Payments.FirstOrDefaultAsync(x => x.OrderId == orderId);
            if (p == null) return null;

            return new PaymentDto
            {
                OrderId = p.OrderId,
                Amount = p.Amount,
                Method = p.Method,
                Status = p.Status,
                PaymentDate = p.PaymentDate
            };
        }

        public async Task<IEnumerable<PaymentDto>> GetByStatusAsync(string status)
        {
            return await _context.Payments
                .Where(p => p.Status == status)
                .Select(p => new PaymentDto
                {
                    OrderId = p.OrderId,
                    Amount = p.Amount,
                    Method = p.Method,
                    Status = p.Status,
                    PaymentDate = p.PaymentDate
                }).ToListAsync();
        }
    }
}
