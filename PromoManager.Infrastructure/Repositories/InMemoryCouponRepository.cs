using System.Collections.Generic;
using System.Linq;
using PromoManager.Domain.Entities;
using PromoManager.Application.Interfaces;

namespace PromoManager.Infrastructure.Repositories
{
    public class InMemoryCouponRepository : ICouponReadRepository, ICouponWriteRepository
    {
        private readonly List<Coupon> lista = new();

        public IEnumerable<Coupon> GetAll() => lista;
        public Coupon? GetByCode(string code) => lista.FirstOrDefault(c => c.Code == code);
        public void Add(Coupon coupon) => lista.Add(coupon);
        public void Delete(string code)
        {
            var cupon = GetByCode(code);
            if (cupon != null) lista.Remove(cupon);
        }
        public void Update(Coupon coupon) { }
    }
}
