using System;

namespace Billing.Domain;

public enum VoucherStatus
{
    Available,
    Activated,
    Expired
}

public class Voucher
{
    public Guid Id { get; private set; }
    public string Code { get; private set; }
    public int Amount { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ExpiresAt { get; private set; }

    public VoucherStatus Status { get; private set; }

    // De quem é este voucher (quem o comprou).
    // Nulo = Estoque de Admin (identificador "ESTOQUE")
    public Guid? OwnerUserId { get; private set; }

    // Quem usou este voucher.
    public Guid? ActivatedByUserId { get; private set; }
    public DateTime? ActivatedAt { get; private set; }

    protected Voucher() { }

    // Construtor para Vouchers de "Estoque" (Admin)
    public Voucher(string code, int amount, DateTime? expiresAt)
    {
        Id = Guid.NewGuid();
        Code = code;
        Amount = amount;
        CreatedAt = DateTime.UtcNow;
        ExpiresAt = expiresAt;
        Status = VoucherStatus.Available;
        OwnerUserId = null; // Nulo indica que é do "ESTOQUE"
    }

    // Construtor para Vouchers "Comprados" por um usuário
    public Voucher(string code, int amount, Guid ownerUserId, DateTime? expiresAt)
    {
        Id = Guid.NewGuid();
        Code = code;
        Amount = amount;
        CreatedAt = DateTime.UtcNow;
        ExpiresAt = expiresAt;
        Status = VoucherStatus.Available;
        OwnerUserId = ownerUserId;
    }

    public bool IsValid()
    {
        return Status == VoucherStatus.Available && (ExpiresAt == null || ExpiresAt > DateTime.UtcNow);
    }

    public void Activate(Guid activationUserId)
    {
        if (!IsValid())
        {
            throw new InvalidOperationException("Voucher não está disponível para ativação.");
        }

        Status = VoucherStatus.Activated;
        ActivatedByUserId = activationUserId;
        ActivatedAt = DateTime.UtcNow;
    }

    public void AssignToUser(Guid ownerUserId)
    {
        if (OwnerUserId != null)
        {
            throw new InvalidOperationException("Voucher já pertence a um usuário.");
        }
        OwnerUserId = ownerUserId;
    }
}