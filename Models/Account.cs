namespace KisiselButceTakip.Models;

/// <summary>
/// Kullanıcının nakit, banka veya kart gibi finansal hesaplarını temsil eder.
/// </summary>
public class Account : BaseEntity
{
    private string _name = string.Empty;
    private decimal _balance;

    public Account()
    {
    }

    public Account(string name, decimal initialBalance = 0m)
    {
        Name = name;
        Balance = initialBalance;
    }

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Hesap adı boş olamaz.", nameof(Name));
            }

            _name = value.Trim();
        }
    }

    public decimal Balance
    {
        get => _balance;
        set => _balance = value;
    }

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Yatırılacak tutar 0'dan büyük olmalıdır.");
        }

        _balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Çekilecek tutar 0'dan büyük olmalıdır.");
        }

        _balance -= amount;
    }

    public override string GetSummary() => $"{Name} ({Balance:N2} TL)";
}
