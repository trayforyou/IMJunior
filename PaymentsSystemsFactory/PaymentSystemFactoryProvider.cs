using IMJunior.PaymentsSystemsFactory.Interfaces;

namespace IMJunior.PaymentsSystemsFactory
{
    public class PaymentSystemFactoryProvider
    {
        private readonly Dictionary<string, IPaymentSystemFactory> _factories;

        public PaymentSystemFactoryProvider()
        {
            _factories = new();

            AddFactory(new QIWIPaymentSystemFactory());
            AddFactory(new WebMoneyPaymentSystemFactory());
            AddFactory(new CardPaymentSystemFactory());
        }

        public bool TryGetFactory(string name, out IPaymentSystemFactory factory) =>
            _factories.TryGetValue(name, out factory);

        public List<string> GetAvailableSystemNames() =>
            _factories.Keys.ToList();

        private void AddFactory(IPaymentSystemFactory factory) => 
            _factories.Add(factory.SystemName, factory);
    }
}