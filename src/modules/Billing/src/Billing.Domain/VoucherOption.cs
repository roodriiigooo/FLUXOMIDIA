using System;

namespace Billing.Domain;

// Representa um "produto" de voucher que um usuário pode comprar (Item C)
public class VoucherOption
{
    public Guid Id { get; private set; }
    public int Amount { get; private set; } // Quantos créditos
    public decimal Price { get; private set; } // Preço em BRL (ex: 50.00)
    public string Description { get; private set; }
    public bool IsActive { get; private set; } // Se está disponível para compra

    protected VoucherOption() { }

    public VoucherOption(int amount, decimal price, string description)
    {
        Id = Guid.NewGuid();
        Amount = amount;
        Price = price;
        Description = description;
        IsActive = true;
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
    public void Update(int newAmount, decimal newPrice, string newDescription)
    {
        Amount = newAmount;
        Price = newPrice;
        Description = newDescription;
    }
}