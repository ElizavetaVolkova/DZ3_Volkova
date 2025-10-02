using dayWeek_enum;

namespace File
{
    class Latypova
    {
        static void Main(string[] args)

        {
            //№1
                        Console.WriteLine("Упражнение 1 (задача с последовательностью)");
            Console.WriteLine("Введите 10 чисел через пробел:");
            string input = Console.ReadLine();
            string[] numbers = input.Split(" "); //чтобы не писать 10 команд под каждое число (делит по пробелам)
            if (numbers.Length == 10)
            {
                int[] posledov = new int[10];
                for (int i = 0; i < 10; i++)
                {
                    if (!int.TryParse(numbers[i], out posledov[i])) // есл не удалось преобразование каждого элемента в число с индексом
                    {
                        Console.WriteLine($"Ошибка! {numbers[i]} не является числом");
                        break;
                    }
;
                }
                int wrongInd = -1;
                for (int i = 0; i < 9; i++)
                {
                    if (posledov[i] > posledov[i + 1])
                    {
                        wrongInd = i + 2;
                        Console.WriteLine($"Номер числа, нарушающего последовательность: {wrongInd}");
                        break;
                    }
                }
            }
            else
            {
                Console.WriteLine("Ошибка! Необходимо ввести 10 чисел");
            }
           
            // №2
            Console.WriteLine("Упражнение 2 (Определение достоинства карты)");
            Console.WriteLine("Введите номер карты (шестёрка - 6; туз - 14): ");
            string[] cards = { "шестёрка", "семёрка", "восьмёрка", "девятка", "десятка", "валет", "дама", "король", "туз" };
            try
            {
                int k = int.Parse(Console.ReadLine());
                int index = k - 6;
                if (k >= 6 && k <= 14)
                {
                    string cardName = cards[index];
                    Console.WriteLine($"Это {cardName}!");
                }
                else
                {
                    Console.WriteLine("Неверный номер карты!");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Неверный формат числа!");
            }
            catch (IndexOutOfRangeException) // если введено число, но не соответствующее номерам
            {
                Console.WriteLine("Неверный номер карты!");
            }

            //№3
            Console.WriteLine("Упражнение 3 (вывод данных в соответствии с таблицей)");
            Console.WriteLine("Введите текст: ");
            string text = Console.ReadLine();
            switch (text.ToLower())//всё преобразовали в нижний регистр
            {
                case "jabroni":
                    Console.WriteLine("Patron Tequila");
                    break;
                case "school counselor":
                    Console.WriteLine("Anything with Alcohol");
                    break;
                case "programmer":
                    Console.WriteLine("Hipster Craft Beer");
                    break;
                case "bike gang member":
                    Console.WriteLine("Moonshine");
                    break;
                case "politician":
                    Console.WriteLine("Your tax dollars");
                    break;
                case "rapper":
                    Console.WriteLine("Cristal");
                    break;
                default:
                    Console.WriteLine("Beer");
                    break;
            }

            // №4
            Console.WriteLine("Упражнение 4 (Вывод дня недели по номеру)");
            Console.WriteLine("Введите номер дня недели: ");
            if (int.TryParse(Console.ReadLine(), out int numWeek))
            {
                if (numWeek >= 1 && numWeek <= 7)
                {
                    DaysOfWeek day = (DaysOfWeek)numWeek;
                    Console.WriteLine($"Это {day}!");
                }
                else
                {
                    Console.WriteLine("К сожалению, неделе только 7 дней!");
                }
            }
            else
            {
                Console.WriteLine("Неверный формат числа!");
            }
           // №5
            Console.WriteLine("Упражнение 5 (Hello Kitty и Barbie Doll)");
            string[] toys = {"Hello Kitty","Bratz","Barbie doll","Smesharik","Winx"};
            int dollCount = 0;
            foreach (string toy in toys)
            {
                if (toy == "Hello Kitty" || toy == "Barbie doll")
                {
                    dollCount++;
                }
            }

            Console.WriteLine($"Количество кукол в сумке: {dollCount}");
        }
    }
}

