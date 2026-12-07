using System;
using System.Globalization;

namespace Лаба_1_ПИС
{
    class Program
    {
        static readonly AZS station = new AZS();

        static void Main()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1 — Добавить запись");
                Console.WriteLine("2 — Показать все записи");
                Console.WriteLine("3 — Удалить запись");
                Console.WriteLine("4 — Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        AddRecord();
                        break;
                    case "2":
                        station.ShowAll();
                        break;
                    case "3":
                        DeleteRecord();
                        break;
                    case "4":
                    case null:
                        return;
                    default:
                        Console.WriteLine("Введите номер пункта от 1 до 4.");
                        break;
                }
            }
        }

        static void AddRecord()
        {
            FuelPrice record = new FuelPrice();

            Console.Write("Тип топлива: ");
            record.FuelType = Console.ReadLine();

            Console.Write("Дата (гггг.мм.дд): ");
            if (!DateTime.TryParseExact(Console.ReadLine(), "yyyy.MM.dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out record.Date))
            {
                Console.WriteLine("Дата указана неверно.");
                return;
            }

            Console.Write("Цена: ");
            string priceText = Console.ReadLine();
            if (priceText == null || !decimal.TryParse(priceText.Replace(',', '.'),
                NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite |
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out record.Price) || record.Price <= 0)
            {
                Console.WriteLine("Цена должна быть числом больше нуля.");
                return;
            }

            station.Add(record);
            Console.WriteLine("Запись добавлена.");
        }

        static void DeleteRecord()
        {
            if (station.Count == 0)
            {
                Console.WriteLine("Нет записей для удаления.");
                return;
            }

            station.ShowAll();
            Console.Write("Номер записи для удаления: ");

            int number;
            if (!int.TryParse(Console.ReadLine(), out number) || !station.DeleteAt(number))
            {
                Console.WriteLine("Запись с таким номером не найдена.");
                return;
            }

            Console.WriteLine("Запись удалена.");
        }
    }
}
