using PromoManager.Domain.Entities;
using System.Collections.Generic;

namespace PromoManager.Application.Interfaces
{
    public interface ICouponReadRepository
    {
        IEnumerable<Coupon> GetAll();
        Coupon? GetByCode(string code);
    }

    public interface ICouponWriteRepository
    {
        void Add(Coupon coupon);
        void Delete(string code);
        void Update(Coupon coupon);
    }
}
