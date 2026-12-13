using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

public interface ITransaction
{
    Guid Id { get; }
    DateTime CreatedAt { get; }
    decimal Amount { get; }

    void Execute();
}

public interface IAccount
{
    string AccountNumber { get; }
    decimal Balance { get; }

    void Deposit(decimal amount);
    void Withdraw(decimal amount);
}

public interface IAuditable
{
    void WriteAuditLog(string message);
}

public enum AccountStatus
{
    Active,
    Blocked,
    Closed
}

public enum TransactionType
{
    Deposit,
    Withdrawal,
    Transfer
}

public enum Currency
{
    UAH,
    USD,
    EUR
}

public abstract class BankAccount : IAccount, IAuditable
{
    public Guid Id { get; private set; }

    public string AccountNumber { get; protected set; }

    public decimal Balance { get; protected set; }

    public AccountStatus Status { get; private set; }

    public Currency Currency { get; set; }

    protected string OwnerName { get; set; }

    protected BankAccount(string ownerName, Currency currency)
    {
        Id = Guid.NewGuid();
        OwnerName = ownerName;
        Currency = currency;
        AccountNumber = Guid.NewGuid().ToString()[..10];
        Balance = 0;
        Status = AccountStatus.Active;
    }

    public abstract void CalculateMonthlyFee();

    public virtual void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive");

        Balance += amount;
    }

    public virtual void Withdraw(decimal amount)
    {
        if (amount <= 0 || amount > Balance)
            throw new InvalidOperationException("Invalid withdrawal");

        Balance -= amount;
    }

    public void WriteAuditLog(string message)
    {
        Console.WriteLine($"[AUDIT] {message}");
    }

    private void BlockAccount()
    {
        Status = AccountStatus.Blocked;
    }
}

public abstract class Transaction : ITransaction
{
    public Guid Id { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public decimal Amount { get; protected set; }

    public string Description { get; set; }

    protected Transaction(decimal amount, string description)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.Now;
        Amount = amount;
        Description = description;
    }

    public abstract void Execute();

    protected void PrintTransactionInfo()
    {
        Console.WriteLine($"{Description}: {Amount}");
    }
}

public class SavingsAccount : BankAccount
{
    public decimal InterestRate { get; set; }

    public int WithdrawalLimit { get; private set; }

    public SavingsAccount(
        string ownerName,
        Currency currency,
        decimal interestRate)
        : base(ownerName, currency)
    {
        InterestRate = interestRate;
        WithdrawalLimit = 5;
    }

    public override void CalculateMonthlyFee()
    {
        Console.WriteLine("Savings account has no monthly fee");
    }

    public void ApplyInterest()
    {
        Balance += Balance * InterestRate / 100;
    }
}

public class CreditAccount : BankAccount
{
    public decimal CreditLimit { get; private set; }

    public decimal InterestRate { get; set; }

    public CreditAccount(
        string ownerName,
        Currency currency,
        decimal creditLimit)
        : base(ownerName, currency)
    {
        CreditLimit = creditLimit;
    }

    public override void CalculateMonthlyFee()
    {
        Console.WriteLine("Credit account monthly fee calculated");
    }

    public override void Withdraw(decimal amount)
    {
        if (amount <= 0 || Balance - amount < -CreditLimit)
            throw new InvalidOperationException("Credit limit exceeded");

        Balance -= amount;
    }

    public void IncreaseCreditLimit(decimal amount)
    {
        CreditLimit += amount;
    }
}

public class DepositTransaction : Transaction
{
    private IAccount _account;

    public DepositTransaction(IAccount account, decimal amount)
        : base(amount, "Deposit")
    {
        _account = account;
    }

    public override void Execute()
    {
        _account.Deposit(Amount);
        PrintTransactionInfo();
    }
}

public class WithdrawalTransaction : Transaction
{
    private IAccount _account;

    public WithdrawalTransaction(IAccount account, decimal amount)
        : base(amount, "Withdrawal")
    {
        _account = account;
    }

    public override void Execute()
    {
        _account.Withdraw(Amount);
        PrintTransactionInfo();
    }
}

public class BankCustomer
{
    public Guid Id { get; private set; }

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public string Email { get; private set; }

    public DateTime RegistrationDate { get; }

    public List<BankAccount> Accounts { get; private set; }

    public BankCustomer(string firstName, string lastName, string email)
    {
        Id = Guid.NewGuid();
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        RegistrationDate = DateTime.Now;
        Accounts = new List<BankAccount>();
    }

    public void AddAccount(BankAccount account)
    {
        Accounts.Add(account);
    }

    private string GetFullName()
    {
        return $"{FirstName} {LastName}";
    }
}

public class Bank
{
    public string Name { get; set; }

    public List<BankCustomer> Customers { get; private set; }

    public Bank(string name)
    {
        Name = name;
        Customers = new List<BankCustomer>();
    }

    public void AddCustomer(BankCustomer customer)
    {
        Customers.Add(customer);
    }

    public int GetCustomerCount()
    {
        return Customers.Count;
    }

    private void PrintBankStatistics()
    {
        Console.WriteLine($"Total customers: {Customers.Count}");
    }
}

public class Program
{
    static string GetAccess(MethodBase method)
    {
        if (method.IsPublic)
            return "public";
        if (method.IsFamily)
            return "protected";
        if (method.IsAssembly)
            return "internal";
        return "private";
    }

    static string GetTypeName(Type type)
    {
        if (type.IsGenericType)
            return $"{type.Name.Split('`')[0]}<{string.Join(", ", type.GetGenericArguments().Select(t => t.Name))}>";
        return type.Name;
    }

    static void ShowTypeInfo(Type type)
    {
        Console.WriteLine($"Тип: {type.Name}");
        Console.WriteLine($"Повне ім'я: {type.FullName}");
        Console.WriteLine($"Збірка: {type.Assembly.GetName().Name}");
        Console.WriteLine($"Базовий тип: {type.BaseType}");

        Type[] interfaces = type.GetInterfaces();
        Console.WriteLine($"Інтерфейси: {(interfaces.Length > 0 ? string.Join(", ", interfaces.Select(i => i.Name)) : "немає")}");

        Console.WriteLine($"Клас: {type.IsClass}, перелічення: {type.IsEnum}, абстрактний: {type.IsAbstract}, запечатаний: {type.IsSealed}, публічний: {type.IsPublic}");

        if (type.IsEnum)
        {
            Console.WriteLine($"Базовий тип значень: {Enum.GetUnderlyingType(type).Name}");
            Console.WriteLine("Значення:");
            foreach (object value in Enum.GetValues(type))
            {
                Console.WriteLine($"  {value} = {Convert.ToInt32(value)}");
            }
            Console.WriteLine();
            return;
        }

        BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

        ConstructorInfo[] constructors = type.GetConstructors(flags);
        Console.WriteLine($"Конструктори ({constructors.Length}):");
        foreach (ConstructorInfo ctor in constructors)
        {
            string parameters = string.Join(", ", ctor.GetParameters().Select(p => $"{GetTypeName(p.ParameterType)} {p.Name}"));
            Console.WriteLine($"  {GetAccess(ctor)} {type.Name}({parameters})");
        }

        FieldInfo[] fields = type.GetFields(flags);
        Console.WriteLine($"Поля ({fields.Length}):");
        foreach (FieldInfo field in fields)
        {
            string access = field.IsPublic ? "public" : field.IsFamily ? "protected" : "private";
            string isStatic = field.IsStatic ? " static" : "";
            Console.WriteLine($"  {access}{isStatic} {GetTypeName(field.FieldType)} {field.Name}");
        }

        PropertyInfo[] properties = type.GetProperties(flags);
        Console.WriteLine($"Властивості ({properties.Length}):");
        foreach (PropertyInfo property in properties)
        {
            MethodInfo getter = property.GetGetMethod(true);
            MethodInfo setter = property.GetSetMethod(true);
            string get = getter != null ? $"{GetAccess(getter)} get; " : "";
            string set = setter != null ? $"{GetAccess(setter)} set; " : "";
            Console.WriteLine($"  {GetTypeName(property.PropertyType)} {property.Name} {{ {get}{set}}}");
        }

        MethodInfo[] methods = type.GetMethods(flags).Where(m => !m.IsSpecialName).ToArray();
        Console.WriteLine($"Методи ({methods.Length}):");
        foreach (MethodInfo method in methods)
        {
            string modifiers = GetAccess(method);
            if (method.IsStatic)
                modifiers += " static";
            if (method.IsAbstract)
                modifiers += " abstract";
            else if (method.GetBaseDefinition().DeclaringType != method.DeclaringType)
                modifiers += " override";
            else if (method.IsVirtual && !method.IsFinal)
                modifiers += " virtual";

            string parameters = string.Join(", ", method.GetParameters().Select(p => $"{GetTypeName(p.ParameterType)} {p.Name}"));
            Console.WriteLine($"  {modifiers} {GetTypeName(method.ReturnType)} {method.Name}({parameters})");
        }
        Console.WriteLine();
    }

    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Bank bank = new Bank("Reflection Bank");

        BankCustomer customer = new BankCustomer(
            "Ivan",
            "Petrenko",
            "ivan@gmail.com"
        );

        SavingsAccount savings = new SavingsAccount(
            "Ivan Petrenko",
            Currency.UAH,
            5.5m
        );

        CreditAccount credit = new CreditAccount(
            "Ivan Petrenko",
            Currency.USD,
            10000m
        );

        customer.AddAccount(savings);
        customer.AddAccount(credit);

        bank.AddCustomer(customer);

        savings.Deposit(5000);
        savings.ApplyInterest();

        DepositTransaction transaction =
            new DepositTransaction(savings, 1000);

        transaction.Execute();

        Console.WriteLine($"Balance: {savings.Balance}");
        Console.WriteLine($"Bank: {bank.Name}");
        Console.WriteLine();

        ShowTypeInfo(typeof(BankCustomer));
        ShowTypeInfo(typeof(DepositTransaction));
        ShowTypeInfo(typeof(Transaction));
        ShowTypeInfo(typeof(TransactionType));
    }
}
