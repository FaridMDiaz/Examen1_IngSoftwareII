using System;

namespace PromoManager.Domain.Entities
{
    public class Coupon
    {
        public Guid Id { get; private set; }
        public string Code { get; private set; }
        public string Kind { get; private set; }
        public decimal Amount { get; private set; }
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? ExpiresAt { get; private set; }

        public Coupon(string kind, decimal amount, DateTime? expiresAt = null)
        {
            Id = Guid.NewGuid();
            Code = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
            Kind = kind;
            Amount = amount;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
            ExpiresAt = expiresAt;
        }

        public void Deactivate()
        {
            if (!IsActive)
                throw new InvalidOperationException("El cupón ya está inactivo.");

            IsActive = false;
        }

        public (bool valid, string? reason) Validate(DateTime now)
        {
            if (!IsActive)
                return (false, "Cupón inactivo");

            if (ExpiresAt.HasValue && ExpiresAt < now)
                return (false, "Cupón expirado");

            return (true, null);
        }
    }
}
