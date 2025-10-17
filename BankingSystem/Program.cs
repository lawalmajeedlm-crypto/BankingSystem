namespace tests
{

    public class BankAccount
    {
        public string AccountNumber { get; private set; }
        public string UserName { get; private set; }
        private string Pin;
        public decimal SavingsBalance { get; private set; }
        public decimal CurrentBalance { get; private set; }
        public BankAccount(string userName, string pin)
        {
            if (!IsValidPin(pin))
            {
                throw new ArgumentException("PIN must be exactly 4 digits.");
            }
            this.UserName = userName;
            this.Pin = pin;
            this.SavingsBalance = 0.0m;
            this.CurrentBalance = 0.0m;
            this.AccountNumber = GenerateAccountNumber();
        }
        private bool IsValidPin(string pin)
        {
            return pin.Length == 4 && pin.All(char.IsDigit);
        }
        private string GenerateAccountNumber()
        {
            var random = new Random();
            const string chars = "0123456789";
            return new string(Enumerable.Repeat(chars, 10).Select(s => s[random.Next(s.Length)]).ToArray());
        }
        public bool VerifyPin(string inputPin)
        {
            return this.Pin == inputPin;
        }
        public void DepositSavings(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Deposit amount must be positive.");
            }
            SavingsBalance += amount;
        }
        public void WithdrawSavings(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Withdrawal amount must be positive.");
            }
            if (amount > SavingsBalance)
            {
                throw new InvalidOperationException("Insufficient funds.");
            }
            SavingsBalance -= amount;
        }
        public void DepositCurrent(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Deposit amount must be positive.");
            }
            CurrentBalance += amount;
        }
        public void WithdrawCurrent(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Withdrawal amount must be positive.");
            }
            if (amount > CurrentBalance)
            {
                throw new InvalidOperationException("Insufficient funds.");
            }
            CurrentBalance -= amount;
        }
        public decimal GetSavingsBalance()
        {
            return SavingsBalance;
        }
        public decimal GetCurrentBalance()
        {
            return CurrentBalance;
        }
    }
    public class Bank
    {
        private List<BankAccount> accounts = new List<BankAccount>();

        public void CreateAccount(string userName, string pin)
        {
            try
            {
                var newAccount = new BankAccount(userName, pin);
                accounts.Add(newAccount);
                Console.WriteLine("Account Created. Details:");
                Console.WriteLine($"\tAccountNumber: {newAccount.AccountNumber}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                throw;
            }
        }
        public BankAccount FindAccount(string accountNumber, string userName, string pin)
        {
            return accounts.FirstOrDefault(a => a.AccountNumber == accountNumber && a.UserName == userName && a.VerifyPin(pin));
        }
    }

    class Program
    {
        private static Bank bank = new Bank();

        static void Main()
        {
            Console.WriteLine("Welcome to EmjayBank");
            Console.WriteLine("Options:");
            Console.WriteLine("\t1. Create Account with EmjayBank");
            Console.WriteLine("\t2. Log In Your Existing Account");
            Console.WriteLine("\t3. Shutdown System");
            Console.Write("Select Operation> ");
            var input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    CreateAccount();
                    break;
                case "2":
                    AccountController();
                    break;
                case "3":
                    Console.WriteLine("All Data Has Been Erased. Goodbye.");
                    break;
            }
        }
        private static void CreateAccount()
        {
            Console.WriteLine("Input Fullname");
            var fullName = Console.ReadLine();
            Console.Clear();
            Console.Write("Input Username: ");
            var userName = Console.ReadLine();
            Console.Clear();
            Console.Write("Input PIN (exactly 4 digits): ");
            var pin = Console.ReadLine();
            Console.Clear();
            try
            {
                bank.CreateAccount(userName, pin);
                Console.WriteLine("Press enter to continue...");
                Console.ReadLine();
                Console.Clear();
                Main();
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Please try again.");
                Console.ReadLine();
                Console.Clear();
                CreateAccount();
            }
        }
        private static void AccountController()
        {
            var systemShutdown = false;
            while (!systemShutdown)
            {
                Console.Write("Enter Bank AccountNumber: ");
                var inputAccountNumber = Console.ReadLine();
                Console.Write("Enter Bank UserName: ");
                var inputUserName = Console.ReadLine();
                Console.Write("Enter PIN: ");
                var inputPin = Console.ReadLine();
                var account = bank.FindAccount(inputAccountNumber, inputUserName, inputPin);
                if (account != null)
                {
                    Console.WriteLine($"Welcome {account.UserName}.");
                    var atmModeShouldClose = false;
                    while (!atmModeShouldClose)
                    {
                        Console.WriteLine("Options:");
                        Console.WriteLine("\t1. Check Saving Balance");
                        Console.WriteLine("\t2. Deposit To Saving Account");
                        Console.WriteLine("\t3. Withdraw From Saving Account");
                        Console.WriteLine("\t4. Check Current Balance");
                        Console.WriteLine("\t5. Deposit To Current Account");
                        Console.WriteLine("\t6. Withdraw From Current Account");
                        Console.WriteLine("\t7. Exit");
                        Console.Write("Choose an Option: ");
                        var input = Console.ReadLine();
                        switch (input)
                        {
                            case "1":
                                Console.Clear();
                                Console.WriteLine($"Saving Balance: {account.GetSavingsBalance()}");
                                break;
                            case "2":
                                Console.Write("Enter Amount to deposit to saving: ");
                                if (decimal.TryParse(Console.ReadLine(), out var savingDeposit))
                                {
                                    try
                                    {
                                        account.DepositSavings(savingDeposit);
                                        Console.Clear();
                                        Console.WriteLine($"New Savings Balance: {account.GetSavingsBalance()}");
                                    }
                                    catch (ArgumentException ex)
                                    {
                                        Console.WriteLine(ex.Message);
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Error: Please Specify Amount For Deposit...");
                                }
                                break;
                            case "3":
                                Console.Write("Enter Amount to withdraw from saving: ");
                                if (decimal.TryParse(Console.ReadLine(), out var savingWithdraw))
                                {
                                    try
                                    {
                                        account.WithdrawSavings(savingWithdraw);
                                        Console.Clear();
                                        Console.WriteLine($"New Savings Balance: {account.GetSavingsBalance()}");
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine(ex.Message);
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Error: Please Specify Amount For Withdraw...");
                                }
                                break;
                            case "4":
                                Console.Clear();
                                Console.WriteLine($"Current Balance: {account.GetCurrentBalance()}");
                                break;
                            case "5":
                                Console.Write("Enter Amount to deposit to Current: ");
                                if (decimal.TryParse(Console.ReadLine(), out var currentDeposit))
                                {
                                    try
                                    {
                                        account.DepositCurrent(currentDeposit);
                                        Console.Clear();
                                        Console.WriteLine($"New Current Balance: {account.GetCurrentBalance()}");
                                    }
                                    catch (ArgumentException ex)
                                    {
                                        Console.WriteLine(ex.Message);
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Error: Please Specify Amount For Deposit...");
                                }
                                break;
                            case "6":
                                Console.Write("Enter Amount to withdraw from Current: ");
                                if (decimal.TryParse(Console.ReadLine(), out var currentWithdraw))
                                {
                                    try
                                    {
                                        account.WithdrawCurrent(currentWithdraw);
                                        Console.Clear();
                                        Console.WriteLine($"New Current Balance: {account.GetCurrentBalance()}");
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine(ex.Message);
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Error: Please Specify Amount For Withdraw...");
                                }
                                break;
                            case "7":
                                Console.Clear();
                                Console.WriteLine("Logging out...");
                                atmModeShouldClose = true;
                                break;
                            case "8":
                                atmModeShouldClose = true;
                                systemShutdown = true;
                                Console.WriteLine("All Data Has Been Erased. Goodbye.");
                                break;
                        }
                    }
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Error: Invalid Account Number, Username, or PIN.");
                    Console.Write("press enter to go back...");
                    Console.ReadLine();
                    Main();
                }
            }
        }
    }
}