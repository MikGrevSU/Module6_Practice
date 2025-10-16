using System;

interface ICostCalculationStrategy
{
    double CalculateCost(double distance, int passengers, string serviceClass, bool isChild, bool isSenior);
}

class AirplaneStrategy : ICostCalculationStrategy
{
    public double CalculateCost(double distance, int passengers, string serviceClass, bool isChild, bool isSenior)
    {
        double basePrice = distance * 0.5;
        if (serviceClass == "business") basePrice *= 2;
        if (isChild) basePrice *= 0.5;
        if (isSenior) basePrice *= 0.7;
        return basePrice * passengers;
    }
}

class TrainStrategy : ICostCalculationStrategy
{
    public double CalculateCost(double distance, int passengers, string serviceClass, bool isChild, bool isSenior)
    {
        double basePrice = distance * 0.2;
        if (serviceClass == "business") basePrice *= 1.5;
        if (isChild) basePrice *= 0.6;
        if (isSenior) basePrice *= 0.8;
        return basePrice * passengers;
    }
}

class BusStrategy : ICostCalculationStrategy
{
    public double CalculateCost(double distance, int passengers, string serviceClass, bool isChild, bool isSenior)
    {
        double basePrice = distance * 0.1;
        if (serviceClass == "business") basePrice *= 1.2;
        if (isChild) basePrice *= 0.5;
        if (isSenior) basePrice *= 0.75;
        return basePrice * passengers;
    }
}

class TravelBookingContext
{
    private ICostCalculationStrategy strategy;

    public TravelBookingContext(ICostCalculationStrategy strategy)
    {
        this.strategy = strategy;
    }

    public void SetStrategy(ICostCalculationStrategy strategy)
    {
        this.strategy = strategy;
    }

    public double Calculate(double distance, int passengers, string serviceClass, bool isChild, bool isSenior)
    {
        if (strategy == null)
            throw new InvalidOperationException("Strategy not set!");
        return strategy.CalculateCost(distance, passengers, serviceClass, isChild, isSenior);
    }
}

class Program
{
    static void Main()
    {
        const double rateToKZT = 500; // 1 у.е. = 500 тенге

        var airplane = new AirplaneStrategy();
        var train = new TrainStrategy();
        var bus = new BusStrategy();

        var context = new TravelBookingContext(airplane);

        Console.Write("Введите транспорт (airplane/train/bus): ");
        string transportType = Console.ReadLine();

        Console.Write("Введите расстояние (км): ");
        double distance = Convert.ToDouble(Console.ReadLine());

        Console.Write("Введите количество пассажиров: ");
        int passengers = Convert.ToInt32(Console.ReadLine());

        Console.Write("Класс обслуживания (economy/business): ");
        string serviceClass = Console.ReadLine();

        Console.Write("Есть дети? (y/n): ");
        bool isChild = Console.ReadLine().ToLower() == "y";

        Console.Write("Есть пенсионеры? (y/n): ");
        bool isSenior = Console.ReadLine().ToLower() == "y";

        if (transportType == "airplane") context.SetStrategy(airplane);
        else if (transportType == "train") context.SetStrategy(train);
        else if (transportType == "bus") context.SetStrategy(bus);
        else
        {
            Console.WriteLine("Неверный тип транспорта!");
            return;
        }

        double cost = context.Calculate(distance, passengers, serviceClass, isChild, isSenior);
        double costKZT = cost * rateToKZT;

        Console.WriteLine($"Стоимость поездки: {costKZT} тенге");
    }
}


// Введите транспорт (airplane/train/bus): bus
// Введите расстояние (км): 520
// Введите количество пассажиров: 56
// Класс обслуживания (economy/business): economy
// Есть дети? (y/n): y
// Есть пенсионеры? (y/n): y
// Стоимость поездки: 546000 тенге

