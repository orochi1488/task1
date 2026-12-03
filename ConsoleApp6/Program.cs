using System.Globalization;
using System.Xml.Schema;

/*                            Значимые(Value typs)                 Ссылочные (Reference typs)
 * Что хранится в переменной:  само знач. данный                  Ссылка (адрес) на данные в куче
 * 
 * Где хранятся данные:        В стеке или внгутри                  Ссылка - в стеке (или внутри объекта),
 *                             объекта, к которму относятся.        сами данные - в куче (heap)
 *                             Сам объект- стек
 *                             
 * Основные типы данных:       byte, sbyte, short,                  string, object, int[], string[], class
 *                             ushort, int, uint,
 *                             long, ulong, float,
 *                             double, decimal,
 *                             bool, char, struct
*/


int[] temps = { -5, 0, 12, 26, 18, -1, 31 };

foreach (int temp in temps)
{
    if (temp < 0)
        Console.WriteLine($"{temp}, холодно, наденьте пуховик");
    else if (temp >= 0 & temp <= 15)
        Console.WriteLine($"{temp}, прохладно, нужна куртка");
    else if (temp >= 16 & temp <= 25)
        Console.WriteLine($"{temp}, тепло, хватит кофты");
    else if (temp > 25)
        Console.WriteLine($"{temp}, жарко, берите футболку");
}




for (int ik = 0; ik < 31; ik++)
{
    if (ik % 3 == 0)
        Console.WriteLine("Fizz");
    else if (ik % 5 == 0)
        Console.WriteLine("Buzz");
    else if (ik % 3 == 0 & ik % 5 == 0)
        Console.WriteLine("FizzBuzz");
    else
        Console.WriteLine(ik);
}




string secret = "csharp123";
int i = 0;
do
{
    Console.Write("Введите пароль: ");
    string parol = Console.ReadLine();

    if (parol == secret)
    {
        Console.WriteLine("Доступ разрешён");
        break;
    }
        
    else
        Console.WriteLine("Пароль не верный");
        i++;
    if (i == 3)
        Console.WriteLine("Аккаунт заблокирован");
}
while (i < 3);






int[] numbers = { 14, 7, 22, 3, 45, 18, 9, 30 };

int maxi = 0;
for (i = 0; i < numbers.Length; i++) 
{ 
    if (numbers[i] > maxi)
        maxi = numbers[i];
}
Console.WriteLine(maxi);

int chet = 0;
foreach (int number in numbers)
{
    if (number % 2 == 0)
        chet = chet + number;
}
Console.WriteLine(chet);

int cou  = 0;
foreach(int number in numbers)
{
    if (number > 10 && number < 25)
        cou++;
}
Console.WriteLine(cou);





int balance = 1000;

while (true)
{
    Console.WriteLine("1 - Показать баланс");
    Console.WriteLine("2 - Пополнить счёт");
    Console.WriteLine("3 — Снять наличные");
    Console.WriteLine("4 — Выход из программы");

    Console.Write("Выберете значение: ");
    string numer = Console.ReadLine();

    switch (numer)
    {
        case "1":
            Console.WriteLine($"Ваш баланс {balance}");
            break;
        case "2":
            Console.WriteLine("Введите суму на которую хотите пополнить");
            int popoln = int.Parse(Console.ReadLine());
            if (balance > 0)
                balance = balance + popoln;
            break;
        case "3":
            Console.Write("Введите сумму которую хотите снять");
            int sn = int.Parse(Console.ReadLine());

            if (sn <= balance)
                balance = balance - sn;
            else
                Console.WriteLine("Недостаточно средств");
            break;
        
        case "4":
            return;
    }

}