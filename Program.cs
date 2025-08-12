using System;
class Dastur
{
    static void Main()
    {

        // Kalkulyator dasturi
        Console.Write("1ta son kiriting: ");
        int son1 = int.Parse(Console.ReadLine());

        Console.Write("yana 1ta son kiriting: ");
        int son2 = int.Parse(Console.ReadLine());

        Console.Write("bu 2ta son bilan qanday arifmetik amal bajarilsin + - * / : ");
        char amal = char.Parse(Console.ReadLine());

        if(amal == '+')
        {
            Console.WriteLine($"{son1} + {son2} = {son1 + son2} | Natija: {son1 + son2}");
        }

        else if(amal == '-')
        {
            Console.WriteLine($"{son1} - {son2} = {son1 - son2} | Natija: {son1 - son2}");
        }

        else if(amal == '*')
        {
            Console.WriteLine($"{son1} * {son2} = {son1 * son2} | Natija: {son1 * son2}");
        }

        else if(amal == '/')
        {
            Console.WriteLine($"{son1} / {son2} = {son1 / son2} | Natija {son1 / son2}");
        }

        else
        {
            Console.WriteLine("Xatolik!, Iltimos (+ - * /) arifmetik amallardan birini kiriting qaytdadan urinib ko'ring");
        }


       // 1 dan N gacha bo'lgan sonlarni yigindisini hisoblash
    Console.Write("musbat son kiriting: ");
    int son = int.Parse(Console.ReadLine());

    int summa = 1;
    int i = 1;
    while(i < son)
    {
        i++;
        summa+=i;
    }
    Console.WriteLine($"Sonlar yig'indisi hisobining natijasi: {summa}");


    // Paritet tekshiruvi:
    Console.Write("son kiriting: ");
    int input = int.Parse(Console.ReadLine());

    if(input %2 == 1)
    {
        Console.WriteLine($"Toq son: {input}");
    }
    else if(input %2 == 0)
    {
        Console.WriteLine($"Juft son: {input}");
    }
    else
    {
        Console.WriteLine("Iltimos son kiriting!");
    }
    }
}