using IMJunior.PaymentsSystems.Interfaces;

namespace IMJunior.PaymentsSystemsFactory.Interfaces
{
    public interface IPaymentSystemFactory
    {
        public string SystemName { get; }
        
        public IPaymentSystem Create();
    }
}