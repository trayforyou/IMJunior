namespace IMJunior
{
    public class OrderForm : IMessager
    {
        private List<string> _systemsNames = new();

        public void ShowPaymentsSystems(List<string> systemsNames)
        {
            if (systemsNames is null)
                throw new ArgumentNullException(nameof(systemsNames));

            _systemsNames = systemsNames.ToList();

            ShowPaymentsSystems();
        }

        public string GetPayName()
        {
            bool isSelectedName = false;
            string input = string.Empty;

            while (isSelectedName == false)
            {
                input = Console.ReadLine();

                if (_systemsNames.Contains(input))
                {
                    isSelectedName = true;
                }
                else
                {
                    ShowMessage("Такого типа платежа не существует");
                    Console.ReadKey();
                    Console.Clear();
                    ShowPaymentsSystems();
                }
            }

            return input;
        }

        public void ShowMessage(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentNullException(nameof(message));

            Console.WriteLine(message);
        }

        private void ShowPaymentsSystems()
        {
            string names = string.Join(", ", _systemsNames);

            ShowMessage($"Мы принимаем: {names}\nКакой системой вы хотите совершить оплату?");
        }
    }
}