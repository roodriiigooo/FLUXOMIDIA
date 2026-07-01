using Billing.Domain;
using Billing.Domain.Ports;
using Microsoft.EntityFrameworkCore;
using Shared.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Shared.Infrastructure.Persistence.Postgres.Repositories;

public class VoucherRepository : IVoucherRepository
{
    private readonly FluxoMidiaDbContext _context;

    public VoucherRepository(FluxoMidiaDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Voucher voucher)
    {
        await _context.Vouchers.AddAsync(voucher);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Voucher voucher)
    {
        _context.Vouchers.Update(voucher);
        await _context.SaveChangesAsync();
    }

    public async Task<Voucher?> GetByCodeAsync(string code)
    {
        return await _context.Vouchers.FirstOrDefaultAsync(v => v.Code == code);
    }

    public async Task<PagedResult<Voucher>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm, bool? isStock)
    {
        var query = _context.Vouchers.AsQueryable();

        if (isStock.HasValue)
        {
            if (isStock.Value)
                query = query.Where(v => v.OwnerUserId == null);
            else
                query = query.Where(v => v.OwnerUserId != null);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            // Busca pelo código ou pelo ID do usuário
            query = query.Where(v => v.Code.Contains(searchTerm) || (v.OwnerUserId.HasValue && v.OwnerUserId.Value.ToString().Contains(searchTerm)));
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(v => v.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Voucher>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }
}