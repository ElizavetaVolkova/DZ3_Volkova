

namespace Metodichka
{
    class TumakovDz
    {
        static void Main(string[] args)

        {
            //№1 и 2
            Console.WriteLine("Упражнение 4.1 и 4.2 (перевод номера в день месяца с обработкой исключения)");
            Console.WriteLine("Введите число от 1 до 365: ");
            if (int.TryParse(Console.ReadLine(), out int numOfday) && numOfday >= 1 && numOfday <= 365)
            //пытается преобразовать в строку в число и если получается, сохраняет в переменную и проверяет числовой диапазон
            {
                int[] dayCount = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 }; //массив с колвом дней в каждом месяце
                string[] months = {"января", "февраля", "марта", "апреля", "мая", "июня",
                                    "июля", "августа", "сентября", "октября", "ноября", "декабря"};
                int month = 0;
                while (numOfday > dayCount[month])
                {
                    numOfday -= dayCount[month];//считает оставшееся кол-во дней, переходящих в числа следующего месяца
                    month++;
                }
                Console.WriteLine($"{numOfday} {months[month]}");
            }
            else
            {
                Console.WriteLine("Ошибка! Необходимо ввести число от 1 до 365");
            }
           // №3
            Console.WriteLine("Дз 4.1 (перевод номера в день месяца с учётом високосного года)");
            Console.WriteLine("Введите год: ");
            int.TryParse(Console.ReadLine(), out int year);
            Console.WriteLine("Введите число от 1 до 365: ");
            int.TryParse(Console.ReadLine(), out int nmbrDay);
            int[] kolvoDay = { 31, 29, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
            string[] mes12 = {"января", "февраля", "марта", "апреля", "мая", "июня",
                                    "июля", "августа", "сентября", "октября", "ноября", "декабря"};
            if ((nmbrDay >= 1 && nmbrDay <= 365) && (year > 1))
            {
                if ((year % 4 == 0 && year % 100 != 0) || (year % 400 == 0))
                {
                    int mes = 0;
                    while (nmbrDay > kolvoDay[mes])
                    {
                        nmbrDay -= kolvoDay[mes];
                        mes++;
                    }
                    Console.WriteLine($"{nmbrDay} {mes12[mes]}");
                }
                else
                {
                    kolvoDay[1] = 28;
                    int mes = 0;
                    while (nmbrDay > kolvoDay[mes])
                    {
                        nmbrDay -= kolvoDay[mes];
                        mes++;
                    }
                    Console.WriteLine($"{nmbrDay} {mes12[mes]}");

                }

            }
            else
            {
                Console.WriteLine("Ошибка! Некорректный ввод данных");
            }
        }
    }
}
