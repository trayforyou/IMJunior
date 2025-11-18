using IMJunior.PaymentsSystems.Interfaces;
using IMJunior.PaymentsSystemsFactory.Interfaces;
using IMJunior.PaymentSystems;

namespace IMJunior.PaymentsSystemsFactory
{
    public class WebMoneyPaymentSystemFactory : IPaymentSystemFactory
    {
        public string SystemName => "WebMoney";

        public IPaymentSystem Create() =>
            new WebMoneyPaymentSystem();
    }
}