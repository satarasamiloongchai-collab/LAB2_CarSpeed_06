using System;

public class car
{
    public static string CheckSpeedStatus(int speed)
    {
        if (speed < 40)
        {
            return "TOO SLOW";
        }
        else if (speed < 80)
        {
            return "OK";
        }
        else if (speed < 120)
        {
            return "TOO FAST";
        }
        else
        {
            return "DIED";
        }
    }
}

public class Program
{
    public static void Main()
    {
        Console.Write("Enter Speed: ");
        int speed = Convert.ToInt32(Console.ReadLine());

        string result = car.CheckSpeedStatus(speed);
        Console.WriteLine(result);
    }
}
