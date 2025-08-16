using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

class FareRule
{
    private double BaseRate { get; set; }
    private double PeakMultiplier { get; set; }
    private double OffPeakMultiplier { get; set; }
    private double AdultMultiplier { get; set; }
    private double StudentMultiplier { get; set; }
    private double SeniorMultiplier { get; set; }

    public FareRule(double baseRate, double peakMultiplier, double offPeakMultiplier, double adultMultiplier, double studentMultiplier, double seniorMultiplier)
    {
        BaseRate = baseRate;
        PeakMultiplier = peakMultiplier;
        OffPeakMultiplier = offPeakMultiplier;
        AdultMultiplier = adultMultiplier;
        StudentMultiplier = studentMultiplier;
        SeniorMultiplier = seniorMultiplier;
    }
    public double CalculateFare(double distance, string timeSlot, string passengerType, string couponCodes)
    {
        double fare = BaseRate * distance;

        fare *= (timeSlot.ToUpper() == "PEAK") ? PeakMultiplier : OffPeakMultiplier;

        switch (passengerType.ToUpper())
        {
            case "ADULT":
                fare *= AdultMultiplier;
        break;
            case "STUDENT":
            fare *= StudentMultiplier;
            break;
        case "SENIOR":
            fare *= SeniorMultiplier;
            break;
        default:
            Console.WriteLine("Unknown passenger type. No multiplier applied.");
            break;
        }
        double discount = ApplyBestCoupon(couponCodes);
        fare -= discount;

        return Math.Max(fare, 0); // Ensure fare is not negative
    }

    private double ApplyBestCoupon(string couponCodes)
    {
        double bestDiscount = 0;
        var codes = couponCodes.Split(',').Select(c => c.Trim().ToUpper()).ToList();

        foreach (var code in codes)
        {
            switch (code)
            {
                case "SAVE10":
                    bestDiscount = Math.Max(bestDiscount, 10);
                    break;
                case "SAVE20":
                    bestDiscount = Math.Max(bestDiscount, 20);
                    break;
                case "SAVE30":
                    bestDiscount = Math.Max(bestDiscount, 30);
                    break;
                default:
                    Console.WriteLine($"Unknown coupon code: {code}. No discount applied.");
                    break;
            }
        }

        return bestDiscount;
    }
}


namespace activity_3_bus_fare_calculator_with_concessions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Fare Calculator!");

            double baseRate = 5.0; // Base rate in currency units
            double peakMultiplier = 1.5;
            double offPeakMultiplier = 1.0;
            double adultMultiplier = 1.0;
            double studentMultiplier = 0.8; // 20% discount for students
            double seniorMultiplier = 0.7; // 30% discount for seniors

            FareRule fareRule = new FareRule(baseRate, peakMultiplier, offPeakMultiplier, adultMultiplier, studentMultiplier, seniorMultiplier);

            double distance = GetPositiveDoubleInput("Enter trip distance (km): ");
            string timeSlot = GetTimeSlotInput();
            string passengerType = GetPassengerTypeInput();
            string couponCodes = GetStringInput("Enter coupon codes (comma-separated): ");

            double fare = fareRule.CalculateFare(distance, timeSlot, passengerType, couponCodes);
            Console.WriteLine($"The total fare for your trip is: {fare:F2}");
        }
        static double GetPositiveDoubleInput(string prompt)
        {
            double value;
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out value) && value > 0)
                {
                    return value;
                }
                Console.WriteLine("Invalid input. Please enter a positive number.");
            }
        }
        static string GetTimeSlotInput()
        {
            string timeSlot;
            while (true)
            {
                Console.Write("Enter time slot (peak/off-peak): ");
                timeSlot = Console.ReadLine().Trim().ToUpper();
                if (timeSlot == "PEAK" || timeSlot == "OFF-PEAK")
                {
                    return timeSlot;
                }
                Console.WriteLine("Invalid input. Please enter 'peak' or 'off-peak'.");
            }
        }

        static string GetPassengerTypeInput()
        {
            string passengerType;
            while (true)
            {
                Console.Write("Enter passenger type (adult/student/senior): ");
                passengerType = Console.ReadLine().Trim().ToUpper();
                if (passengerType == "ADULT" || passengerType == "STUDENT" || passengerType == "SENIOR")
                {
                    return passengerType;
                }
                Console.WriteLine("Invalid input. Please enter 'adult', 'student', or 'senior'.");
            }
        }

        static string GetStringInput(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine();
        }
    }
}




