using Microsoft.AspNetCore.DataProtection;

namespace ProductRoleApp.Services
{
    public interface IPriceProtector
    {
        string Protect(decimal price);
        decimal Unprotect(string protectedPrice);
    }

    public class PriceProtector : IPriceProtector
    {
        private readonly IDataProtector _protector;

        public PriceProtector(IDataProtectionProvider provider)
        {
            _protector = provider.CreateProtector("ProductPriceProtector");
        }

        public string Protect(decimal price) => _protector.Protect(price.ToString());

        public decimal Unprotect(string protectedPrice)
        {
            var str = _protector.Unprotect(protectedPrice);
            return decimal.TryParse(str, out var result) ? result : 0;
        }
    }
}
