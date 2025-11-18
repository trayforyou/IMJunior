using IMJunior.PaymentsSystemsFactory;
using IMJunior.PaymentsSystemsFactory.Interfaces;

namespace IMJunior
{
    class Program
    {
        static void Main(string[] args)
        {
            PaymentSystemFactoryProvider repository = new PaymentSystemFactoryProvider();
            OrderForm form = new OrderForm();

            form.ShowPaymentsSystems(repository.GetAvailableSystemNames());

            if (repository.TryGetFactory(form.GetPayName(), out IPaymentSystemFactory paymentSystemFactory) == false)
                throw new InvalidOperationException();

            PaymentProcessor paymentProcessor = new PaymentProcessor(paymentSystemFactory);

            form.ShowMessage(paymentProcessor.Pay());
            form.ShowMessage(paymentProcessor.GetState());
            form.ShowMessage(paymentProcessor.GetResult());

            Console.ReadKey();
        }
    }
}