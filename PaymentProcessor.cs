using IMJunior.PaymentsSystems.Interfaces;
using IMJunior.PaymentsSystemsFactory.Interfaces;

namespace IMJunior
{
    public class PaymentProcessor
    {
        private readonly IPaymentSystem _paymentSystem;

        public PaymentProcessor(IPaymentSystemFactory paymentSystamFabric)
        {
            _paymentSystem = paymentSystamFabric.Create();
        }

        public string Pay() =>
            _paymentSystem.Pay();

        public string GetState() =>
            $"Вы оплатили с помощью {_paymentSystem.Name}\nПроверка платежа через {_paymentSystem.Name}...";

        public string GetResult()
        {
            if (_paymentSystem.IsSuccess)
                return ("Оплата прошла успешно!");
            else
                return ("Оплата не прошла!");
        }
    }
}