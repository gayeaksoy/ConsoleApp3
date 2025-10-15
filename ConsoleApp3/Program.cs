// Fig. 7.3: MaximumFinder_WithValidation.cs
// Method Maximum with three parameters and input validation.
using System;
using System.Globalization;

class MaximumFinder
{
    static void Main()
    {
        // kullanıcıdan güvenli şekilde üç ondalıklı sayı al
        double number1 = ReadDouble("Enter first floating-point value: ");
        double number2 = ReadDouble("Enter second floating-point value: ");
        double number3 = ReadDouble("Enter third floating-point value: ");

        // üç değerin maksimumunu belirle
        double maximumValue = Maximum(number1, number2, number3);

        // sonucu göster
        Console.WriteLine();
        Console.WriteLine("Maximum value is: " + maximumValue);
    }

    // kullanıcıdan geçerli bir double alınana kadar tekrar sorar
    static double ReadDouble(string prompt)
    {
        double value;
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (input is null)
            {
                Console.WriteLine("Girdi alınamadı. Lütfen tekrar deneyin.");
                continue;
            }

            // önce yerel kültürde dene, başarısızsa invariant (nokta/virgül farkı için)
            if (double.TryParse(input, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out value) ||
                double.TryParse(input, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out value))
            {
                return value;
            }

            Console.WriteLine("Geçersiz sayı. Lütfen örn. 3.14 veya 2,5 şeklinde tekrar girin.");
        }
    }

    // üç double parametrenin maksimumunu döner
    static double Maximum(double x, double y, double z)
    {
        double maximumValue = x; // x'i başlangıçta en büyük kabul et

        if (y > maximumValue)
        {
            maximumValue = y;
        }

        if (z > maximumValue)
        {
            maximumValue = z;
        }

        return maximumValue;
    }
}

