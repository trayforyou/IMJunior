using IMJunior.PaymentsSystems.Interfaces;

namespace IMJunior.PaymentSystems
{
    public class CardPaymentSystem : IPaymentSystem
    {
        private bool _isSuccess = false;

        public string Pay()
        {
            _isSuccess = true;

            return "Вызов API банка эмиттера карты Card...";
        }

        public string Name => "Card";
        public bool IsSuccess => _isSuccess;
    }
}