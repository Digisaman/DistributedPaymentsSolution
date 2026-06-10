using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Core.Domain.Entities;
using Core.Application.Dtos;

namespace Infrastructure.Persistence.Queries
{
    public class GetHighThroughputPaymentHistoryQuery
    {
        private readonly ApplicationDbContext _context;

        public GetHighThroughputPaymentHistoryQuery(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<PaymentDto>> ExecuteAsync(Guid merchantId, int page, int pageSize)
        {
            return await _context.Payments
                .Where(p => p.MerchantId == merchantId)
                .AsNoTracking()
                .OrderByDescending(p => p.CreatedAtUtc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new PaymentDto
                {
                    TransactionId = p.Id,
                    Amount = p.Amount,
                    Status = p.Status,
                    Timestamp = p.CreatedAtUtc
                })
                .ToListAsync();
        }
    }
}