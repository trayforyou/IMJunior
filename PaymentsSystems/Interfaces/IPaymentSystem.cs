namespace IMJunior.PaymentsSystems.Interfaces
{
    public interface IPaymentSystem
    {
        public string Pay();

        public bool IsSuccess { get; }
        public string Name { get; }
    }
}