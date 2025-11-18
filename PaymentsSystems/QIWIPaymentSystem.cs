using IMJunior.PaymentsSystems.Interfaces;

namespace IMJunior.PaymentsSystems
{
    public class QIWIPaymentSystem : IPaymentSystem
    {
        private bool _isSuccess = false;

        public string Pay()
        {
            _isSuccess = true;
            return "Перевод на страницу QIWI...";
        }

        public string Name => "QIWI";
        public bool IsSuccess => _isSuccess;
    }
}