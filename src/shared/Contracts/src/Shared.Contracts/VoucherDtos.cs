using System;
using System.Collections.Generic;

namespace Shared.Contracts;

public enum VoucherStatus
{
    Available,
    Activated,
    Expired
}

public class VoucherDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public int Amount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public VoucherStatus Status { get; set; }
    public Guid? OwnerUserId { get; set; }
    public Guid? ActivatedByUserId { get; set; }
    public DateTime? ActivatedAt { get; set; }

    // Propriedade extra para exibição
    public string OwnerUsername { get; set; } = string.Empty;
}