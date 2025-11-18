using IMJunior.PaymentsSystems.Interfaces;
using IMJunior.PaymentsSystemsFactory.Interfaces;
using IMJunior.PaymentSystems;

namespace IMJunior.PaymentsSystemsFactory
{
    public class CardPaymentSystemFactory : IPaymentSystemFactory
    {
        public string SystemName => "Card";

        public IPaymentSystem Create() =>
            new CardPaymentSystem();
    }
}