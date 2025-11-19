using System;
using System.Net.NetworkInformation;



namespace DelegatesEvents
{
    //1
    /*public record Triangle(double A, double B, double C);
     
     public static class Extensions //метод расширения, удваивающий значение типа double
    {
        public static double DoubleValue(this double value)  //указывает на расширяемый тип
        {
            return value * 2;
        }
    }*/

}

//2
class CreditCard
{
    public string CardNumber { get; private set; }        //поля 
    public string OwnerName { get; private set; }         
    public DateTime ExpirationDate { get; private set; }  
    public int PIN { get; private set; }                  
    public double CreditLimit { get; private set; }       
    public double Money { get; private set; }             

    

    public event Action<double> OnDeposit;       //события, которые будут вызваны при выполнении действий
    public event Action<double> OnWithdraw;     
    public event Action OnCreditStart;          
    public event Action<double> OnTargetReached;
    public event Action<int> OnPinChanged;     


    public CreditCard(string number, string owner, DateTime date, int pin, double limit, double money)
    { //конструктор 
        CardNumber = number;
        OwnerName = owner;
        ExpirationDate = date;
        PIN = pin;
        CreditLimit = limit;
        Money = money;
    }

    public void Deposit(double amount) //метод пополнения счета
    {
        Money += amount;
        OnDeposit?.Invoke(amount); //вызов события
    }

   
    public void Withdraw(double amount)  //метод снятия средств
    {
        if (Money >= amount)
        {
            Money -= amount;
            OnWithdraw?.Invoke(amount); 
        }
        else if (Money + CreditLimit >= amount)
        {
            
            OnCreditStart?.Invoke();
            CreditLimit -= (amount - Money);
            Money = 0;
            OnWithdraw?.Invoke(amount);
        }
        else
        {
            Console.WriteLine("error");
        }
    }

    public void ChangePin(int newPin) //смена пин кода
    {
        PIN = newPin;
        OnPinChanged?.Invoke(newPin);
    }

    public void CheckTarget(double target) //проверка достижения суммы
    {
        if (Money >= target)
        {
            OnTargetReached?.Invoke(Money);
        }
    }
}


class Program
{
    static void Main()
    {
        //1

        //невозвращающий делегат и метод отображения
        /*Action showTime = () =>
        {
            Console.WriteLine("current time: " + DateTime.Now.ToLongTimeString());
        };

        Action showDate = () =>
        {
            Console.WriteLine("current date: " + DateTime.Now.ToShortDateString());
        };

        Action showDayOfWeek = () =>
        {
            Console.WriteLine("day of the week: " + DateTime.Now.DayOfWeek);
        };

        Func<double, double, double> rectangleArea = (a, b) =>
        {
            return a * b;
        };

        Func<Triangle, double> triangleArea = (t) =>
        {
            double p = (t.A + t.B + t.C) / 2;  //полупериметр
            return Math.Sqrt(p * (p - t.A) * (p - t.B) * (p - t.C));
        };

        Predicate<Triangle> isTriangleValid = (t) =>  //возможность существования треугольника
        {
            return t.A + t.B > t.C &&
                   t.A + t.C > t.B &&
                   t.B + t.C > t.A;
        };


        Console.WriteLine("   day and time   ");
        showTime();
        showDate();
        showDayOfWeek();

        Console.WriteLine("\n    area of a triangle    ");
        Console.WriteLine("area 5 x 10 = " + rectangleArea(5, 10));

        Console.WriteLine("\n    area of a triangle    ");
        Triangle tri = new Triangle(3, 4, 5);

        if (isTriangleValid(tri))
        {
            Console.WriteLine("area of a triangle = " + triangleArea(tri));
        }
        else
        {
            Console.WriteLine("error");
        }*/ 


        //2

        var card = new CreditCard(    //объект кредитной карты
                "1234 5678 4321 1121",
                "Lois Powell",
                new DateTime(2027, 12, 1),
                1234,
                2000,
                500
        );

        //лямбда-выражения для обработки событий
        card.OnDeposit += (sum) => Console.WriteLine($"[event] top up for {sum} grn");
        card.OnWithdraw += (sum) => Console.WriteLine($"[event] withdrawal {sum} grn");
        card.OnCreditStart += () => Console.WriteLine("[event] the use of credit funds has begun");
        card.OnTargetReached += (sum) => Console.WriteLine($"[event] amount reached: {sum} grn");
        card.OnPinChanged += (pin) => Console.WriteLine($"[event] PIN changed to {pin}");


        Console.WriteLine("\n      CARD   \n");

        card.Deposit(300);     //пополнение
        card.Withdraw(1000);   //снятие 
        card.ChangePin(4321);  //изменение PIN

        card.CheckTarget(700); 
        Console.WriteLine($"\ncurrent balance: {card.Money} grn");
        Console.WriteLine($"credit balance: {card.CreditLimit} grn");
    }
}
    

