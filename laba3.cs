using System;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.X86;
namespace PROD
{
    class laba3
    {

        // главная часть кода!

        static void Main()
        {
            string menu;
            int menu_a;
            bool working_menu = true;
            bool exit_menu = false;
            while (working_menu == true)
            {
                Console.WriteLine("1. Отгадай ответ");
                Console.WriteLine("2. Об авторе");
                Console.WriteLine("3. Сортировка массива");
                Console.WriteLine("4. Exit");
                menu = Console.ReadLine();
                if (int.TryParse(menu, out menu_a))
                {
                    switch (menu_a)
                    {
                        case 1:
                            firstCase();
                            break;

                        case 2:
                            secondCase();
                            break;

                        case 3:
                            thirdCase();
                            break;

                        case 4:
                            FourthCase(ref exit_menu, ref working_menu);
                            break;

                        default:
                            Console.WriteLine("Ошибка! вы ввели недопустимое значение!");
                            break;
                    }

                }
                else
                {
                    Console.WriteLine("вы ввели не число!");
                }


            }


        }

        // угадайка

        public static void firstCase()
        {
            bool game = gameprocesss();
            bool gm = true;
            while (gm == true)
            {
                if (game == false)
                {
                    Console.WriteLine("Хотите сыграть еще раз? (д - да, н - нет)");
                    string play_again = Console.ReadLine();
                    switch (play_again)
                    {
                        case "д":
                            game = gameprocesss();
                            break;
                        case "н":
                            gm = false;
                            break;
                        default:
                            Console.WriteLine("Ошибка! вы ввели недопустимое значение!");
                            break;
                    }

                
                }
            }
        }
        // инфа обо мне

        public static void secondCase()
        {
            Console.WriteLine("ФИО: Хафизов Ян Минзофарович");
            Console.WriteLine("Номер группы: 6105-090301D");
        }

        // выход

        public static void FourthCase(ref bool exit_menu, ref bool working_menu)
        {
            string exit_option;
            exit_menu = true;
            while (exit_menu == true)
            {
                Console.WriteLine("Вы точно хотите выйти?");
                Console.WriteLine("д - да");
                Console.WriteLine("н - нет");
                exit_option = Console.ReadLine();
                switch (exit_option)
                {
                    case "д":
                        exit_menu = false;
                        working_menu = false;
                        break;
                    case "н":
                        exit_menu = false;
                        break;
                    default:
                        Console.WriteLine("Ошибка! вы ввели недопустимое значение!");
                        break;
                }
            }
        }

        // сортировка

        public static void thirdCase()
        {
            Console.WriteLine("\n========== СРАВНЕНИЕ СОРТИРОВОК ==========\n");

            int[] originalArr = arraymaker(out int realsize);
            if (originalArr == null)
            {
                return;
            }

            Console.WriteLine("\n--- ПУЗЫРЬКОМ ---");
            Stopwatch sw1 = Stopwatch.StartNew();
            int[] sorted1 = firstSortCase(originalArr, realsize);
            sw1.Stop();
            Console.WriteLine($"Отсортированный массив: {string.Join(" ", sorted1)}");
            double microseconds1 = sw1.ElapsedTicks * 1000000.0 / Stopwatch.Frequency;
            Console.WriteLine($"Время: {microseconds1:F2} мкс\n");

            Console.WriteLine("--- ВЫБОРОМ ---");
            Stopwatch sw2 = Stopwatch.StartNew();
            int[] sorted2 = secondSortCase(originalArr, realsize);
            sw2.Stop();
            Console.WriteLine($"Отсортированный массив: {string.Join(" ", sorted2)}");
            double microseconds2 = sw2.ElapsedTicks * 1000000.0 / Stopwatch.Frequency;
            Console.WriteLine($"Время: {microseconds2:F2} мкс\n");

            Console.WriteLine("========== РЕЗУЛЬТАТ ==========");
            if (microseconds1 < microseconds2)
                Console.WriteLine($"Пузырьком быстрее! (разница: {microseconds2 - microseconds1:F2} мкс)");
            else if (microseconds2 < microseconds1)
                Console.WriteLine($"Выбором быстрее! (разница: {microseconds1 - microseconds2:F2} мкс)");
            else
                Console.WriteLine("Одинаковое время!");
        }

        // сортировка пузырьком

        public static int[] firstSortCase(int[] originalArr, int realsize)
        {
            int[] arr = new int[realsize];
            Array.Copy(originalArr, arr, realsize);

            if (arr == null)
            {
                return null;
            }
            for (int i = 0; i < realsize - 1; i++)
            {
                for (int j = 0; j < realsize - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
            return arr;
        }

        // сортировка выбором

        public static int[] secondSortCase(int[] originalArr, int realsize)
        {
            int[] arr = new int[realsize];
            Array.Copy(originalArr, arr, realsize);

            if (arr == null)
            {
                return null;
            }
            for (int i = 0; i < realsize - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < realsize; j++)
                {
                    if (arr[j] < arr[minIndex])
                    {
                        minIndex = j;
                    }
                }
                int temp = arr[minIndex];
                arr[minIndex] = arr[i];
                arr[i] = temp;
            }
            return arr;
        }

        //проверка ввода числа типа дабл

        public static double GetDoubleInput(string zapros)
        {
            double value;
            string input;

            while (true)
            {
                Console.WriteLine(zapros);
                input = Console.ReadLine();

                if (double.TryParse(input, out value))
                {
                    return value;
                }
                else
                {
                    Console.WriteLine("Ошибка! Введите корректное число:");
                }
            }
        }

        // вычисление результата

        public static double getresult()
        {
            double resulta;
            const double e = Math.E;
            double alfa_a = GetDoubleInput("Введите значение альфа: ");
            double chislitel = Math.Sin(alfa_a) + Math.Tan(2 * alfa_a);
            double znamenatel = Math.Sqrt(Math.Log(Math.Pow(e, 2), 3));
            resulta = chislitel / znamenatel;
            return resulta;
        }

        //процесс игры

        public static bool gameprocesss()
        {
            double result = getresult();
            int count = 0;
            while (count < 3)
            {
                double guess_a = GetDoubleInput("Введите ваш ответ, у вас осталось " + (3 - count) + " попыток: ");
                if (guess_a == result)
                {
                    Console.WriteLine("Отлично! вы выграли!");
                    return false;
                }
                else count++;

            }

            if (count == 3)
            {
                Console.WriteLine("Вы проиграли! ответ был " + result);
                return false;
            }
            else
            {
                return false;
            }
        }

        //создание массива

        public static int[] arraymaker(out int size)
        {
            Random random = new Random();
            Console.WriteLine("Введите размер массива (до 10):");
            if (!int.TryParse(Console.ReadLine(), out size))
            {
                Console.WriteLine("Ошибка ввода!");
                return null;
            }

            if (!ValidateArraySize(size))
            {
                return null;
            }

            int[] arr = new int[size];
            for (int i = 0; i < size; i++)
            {
                arr[i] = random.Next(1, 100); // случайные значения от 1 до 100
                Console.Write(arr[i] + " ");
            }

            return arr;
        }

        // Метод для получения копии массива
        public static int[] GetArrayCopy(out int realsize)
        {
            int[] originalArr = arraymaker(out int size);
            realsize = size;

            int[] arrCopy = new int[size];
            Array.Copy(originalArr, arrCopy, size);

            return arrCopy;
        }

        // проверка размера массива
        public static bool ValidateArraySize(int size)
        {
            if (size <= 0)
            {
                Console.WriteLine("Размер должен быть больше нуля!");
                return false;
            }
            if (size > 10)
            {
                Console.WriteLine("Размер должен быть меньше или равен 10!");
                return false;
            }
            return true;
        }

    }
}
