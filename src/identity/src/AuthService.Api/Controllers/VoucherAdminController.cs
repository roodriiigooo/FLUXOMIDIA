using AuthService.Domain;
using AuthService.Domain.Ports;
using Billing.Domain;
using Billing.Domain.Ports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Contracts;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AuthService.Api.Controllers;

[ApiController]
[Route("api/admin/vouchers")]
[Authorize(Roles = UserRoles.Admin)]
public class VoucherAdminController : ControllerBase
{
    private readonly IVoucherRepository _voucherRepository;
    private readonly IUserRepository _userRepository;

    public VoucherAdminController(IVoucherRepository voucherRepository, IUserRepository userRepository)
    {
        _voucherRepository = voucherRepository;
        _userRepository = userRepository;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<Voucher>>> GetAllVouchers(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 15,
        [FromQuery] string? searchTerm = null,
        [FromQuery] bool? isStock = null)
    {
        var result = await _voucherRepository.GetAllAsync(pageNumber, pageSize, searchTerm, isStock);
        return Ok(result);
    }

    public record GenerateVoucherRequest(int Amount, DateTime? ExpiresAt);
    [HttpPost]
    public async Task<IActionResult> GenerateVoucher([FromBody] GenerateVoucherRequest request)
    {
        // Gera um código aleatório simples
        var code = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
        var voucher = new Voucher(code, request.Amount, request.ExpiresAt);

        await _voucherRepository.AddAsync(voucher);
        return Ok(voucher);
    }

    public record AssignVoucherRequest(string Username);
    [HttpPost("{code}/assign")]
    public async Task<IActionResult> AssignVoucher(string code, [FromBody] AssignVoucherRequest request)
    {
        var voucher = await _voucherRepository.GetByCodeAsync(code);
        if (voucher is null) return NotFound("Voucher não encontrado.");
        if (voucher.OwnerUserId is not null) return BadRequest("Voucher já pertence a um usuário.");

        var user = await _userRepository.GetByUsernameAsync(request.Username);
        if (user is null) return NotFound("Usuário não encontrado.");

        voucher.AssignToUser(user.Id);
        await _voucherRepository.UpdateAsync(voucher);

        return Ok(voucher);
    }
}