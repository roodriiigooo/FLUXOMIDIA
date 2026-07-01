using Billing.Domain;
using Shared.Contracts; // Para PagedResult
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Billing.Domain.Ports;

public interface IVoucherRepository
{
    Task AddAsync(Voucher voucher);
    Task UpdateAsync(Voucher voucher);
    Task<Voucher?> GetByCodeAsync(string code);
    Task<PagedResult<Voucher>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm, bool? isStock);
}