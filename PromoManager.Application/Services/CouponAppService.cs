using System;
using System.Collections.Generic;
using PromoManager.Domain.Entities;
using PromoManager.Application.Interfaces;

namespace PromoManager.Application.Services
{
    public class CouponAppService
    {
        private readonly ICouponReadRepository repositorioLectura;
        private readonly ICouponWriteRepository repositorioEscritura;

        public CouponAppService(ICouponReadRepository readRepo, ICouponWriteRepository writeRepo)
        {
            repositorioLectura = readRepo;
            repositorioEscritura = writeRepo;
        }

        public Coupon Create(string kind, decimal amount, DateTime? expiresAt = null)
        {
            var cupon = new Coupon(kind, amount, expiresAt);
            repositorioEscritura.Add(cupon);
            return cupon;
        }

        public IEnumerable<Coupon> List() => repositorioLectura.GetAll();

        public Coupon? GetByCode(string code) => repositorioLectura.GetByCode(code);

        public void Deactivate(string code)
        {
            var cupon = repositorioLectura.GetByCode(code) ?? throw new KeyNotFoundException("Cupón no encontrado.");
            cupon.Deactivate();
            repositorioEscritura.Update(cupon);
        }

        public void Delete(string code) => repositorioEscritura.Delete(code);

        public (bool valid, string? reason) Validate(string code)
        {
            var cupon = repositorioLectura.GetByCode(code);
            if (cupon == null)
                return (false, "Cupón no encontrado.");

            return cupon.Validate(DateTime.UtcNow);
        }
    }
}
