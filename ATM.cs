// დავალება: ბანკომატი (ATM). ლექცია 06, მეთოდები.

/*
ჩემი მეთოდები (სახელი და რას აკეთებს):
1)VerifyPin() - 3 ჯერ ეკითხება პინ კოდს და თუ სწორად შეიყვანს აბრუნებს true-ს
2)PrintMenu() - მენიუს ღილაკებს აჩვენებს
3)PrintBalance() - აჩვენებს რამდენი თანხაა ბალანსზე
4)TakeMoney() - ბალანსს აკლებს თანხას
5)GetAmount() - თანხას ეკითხება და აბრუნებს თანხას
6)AddMoney() - ბალანსს უმატებს  თანხას
*/

Console.OutputEncoding = System.Text.Encoding.UTF8; // ქართული ასოებისთვის, არ წაშალო

// dotnet run "ATM.cs"

const string RightPinCode = "1234";
const int MaxAttemps = 3;
const decimal startBalance = 500m;

static bool VerifyPin(int attempsLeft, string RightPinCode)
{
    while (attempsLeft > 0)
    {
        Console.Write("PIN კოდი: ");
        if (Console.ReadLine() == RightPinCode)
        {
            return true;
        }
        attempsLeft--;

        if (attempsLeft != 0)
            Console.WriteLine($"არასწორი PIN. დარჩა ცდა: {attempsLeft}");
    }
    return false;
}
static void PrintMenu()
{
    Console.WriteLine();
    Console.WriteLine("1 - ბალანსი");
    Console.WriteLine("2 - თანხის შეტანა");
    Console.WriteLine("3 - თანხის გატანა");
    Console.WriteLine("0 - გასვლა");
    Console.Write("აირჩიე: ");
}
static void PrintBalance(decimal balance)
{
    Console.WriteLine($"ბალანსი: {balance:F2} ₾");
}
static void TakeMoney(ref decimal balance)
{
    decimal amount = GetAmount("რამდენი გაგაქვს: ");

    if (amount % 10 != 0)
    {
        Console.WriteLine("თანხა 10-ის ჯერადი უნდა იყოს.");
    }
    else if (amount > balance)
    {
        Console.WriteLine("ბალანსზე არასაკმარისი თანხაა.");
    }
    else
    {
        balance -= amount;
        Console.WriteLine("თანხა გაცემულია.");
        PrintBalance(balance);
    }
}
static decimal GetAmount(string text)
{
    while (true)
    {
        Console.Write(text);
        string money = Console.ReadLine()!;
        if (decimal.TryParse(money, out decimal amount) && amount > 0)
        {
            return amount;
        }
        Console.WriteLine("შეცდომა: შეიყვანე 0-ზე მეტი რიცხვი.");
    }
}
static void AddMoney(ref decimal balance)
{
    decimal amount = GetAmount("რამდენი შეგაქვს: ");
    balance += amount;
    Console.WriteLine("თანხა შეტანილია.");
    PrintBalance(balance);
}

decimal balance = startBalance;
bool isLogIned = VerifyPin(MaxAttemps, RightPinCode);
if (!isLogIned)
{
    Console.WriteLine("ბარათი დაბლოკილია.");
    return;
}

while (isLogIned)
{
    PrintMenu();
    switch (Console.ReadLine())
    {
        case "1":
            PrintBalance(balance);
            break;
        case "2":
            AddMoney(ref balance);
            break;
        case "3":
            TakeMoney(ref balance);
            break;
        case "0":
            isLogIned = false;
            break;
        default:
            Console.WriteLine("ასეთი მოქმედება არ არის.");
            break;
    }
}
