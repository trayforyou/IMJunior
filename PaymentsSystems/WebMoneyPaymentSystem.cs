using IMJunior.PaymentsSystems.Interfaces;

namespace IMJunior.PaymentsSystems
{
    public class WebMoneyPaymentSystem : IPaymentSystem
    {
        private bool _isSuccess = false;

        public string Pay()
        {
            _isSuccess = true;

            return "Вызов API WebMoney...";
        }

        public string Name => "WebMoney";
        public bool IsSuccess => _isSuccess;
    }
}