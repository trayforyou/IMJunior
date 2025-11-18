using IMJunior.PaymentsSystems.Interfaces;
using IMJunior.PaymentsSystemsFactory.Interfaces;
using IMJunior.PaymentSystems;

namespace IMJunior.PaymentsSystemsFactory
{
    public class QIWIPaymentSystemFactory : IPaymentSystemFactory
    {
        public string SystemName => "QIWI";

        public IPaymentSystem Create() =>
            new QIWIPaymentSystem();
    }
}