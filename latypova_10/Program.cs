using latypova_10.Classes;
using System;
using System.IO;

namespace latypova_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Task1();
            Task2();
        }

        #region Задача 1

        public static void Task1()
        {
            Console.WriteLine("Задача 1 - Написать программу для выбора, кто из студентов посещает то или иное мероприятие с учетом их посещаемости");

            string studentsPath = "..\\..\\Files\\students.txt";
            string eventsPath = "..\\..\\Files\\events.txt";

            var manager = new EventManager();

            try
            {
                manager.StudentsFromFile(studentsPath);
                manager.EventsFromFile(eventsPath);

                Console.WriteLine("Введите название мероприятия:");
                var eventName = Console.ReadLine();

                Console.WriteLine("Введите дату розыгрыша на мероприятие (формат: 01.01.2000):");
                if (!DateTime.TryParse(Console.ReadLine(), out var date))
                {
                    Console.WriteLine("Неверный формат ввода даты");
                    return;
                }

                Console.WriteLine("Введите нужное количество участников:");
                if (!int.TryParse(Console.ReadLine(), out int studentsNeeded) || studentsNeeded <= 0)
                {
                    Console.WriteLine("Неверный формат ввода количества студентов");
                    return;
                }

                Console.WriteLine("Введите максимально возможное количество людей от группы:");
                if (!int.TryParse(Console.ReadLine(), out int maxGroup) || maxGroup <= 0)
                {
                    Console.WriteLine("Неверный формат ввода количества людей от группы");
                    return;
                }

                manager.HoldingAnEvent(eventName, date, studentsNeeded, maxGroup, eventsPath);

                Console.WriteLine("\nТекущий список мероприятий в файле:");

                foreach (var line in File.ReadAllLines(eventsPath))
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        var parts = line.Split(';');

                        Console.WriteLine($"\nДата: {parts[0]}, мероприятие: {parts[1]}");
                        Console.WriteLine("Участники:");

                        for (int i = 2; i < parts.Length - 1;  i += 2)
                        {
                            Console.Write($"{parts[i]} ({parts[i + 1]}), ");
                        }

                        Console.WriteLine();
                    }
                }
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"\nOшибка: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"\nOшибка: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nOшибка: {ex.Message}");
            }

            Console.ReadKey();
        }

        #endregion

        #region Задача 2

        public static void Task2()
        {
            Console.WriteLine("\nЗадача 2 - Написать программу для слежения за интересующим событием, вывести реакцию в случае совпадения хобби с событием");

            var eventTracker = new EventTracker();

            var first = new Person("Маша");
            first.Hobbies.Add(new Hobby("Релиз нового альбома Вани Дмитриенко:(", "Ну наконец-то! Так долго ждала!"));
            first.Hobbies.Add(new Hobby("Выход в кино фильма 'Голодные игры: Рассвет Жатвы'", "Бегу скорее покупать билеты на фильм!"));
            first.Hobbies.Add(new Hobby("Релиз GTA VI", "Ура! Получу зарплату и куплю себе игру!"));

            var second = new Person("Кирилл");
            second.Hobbies.Add(new Hobby("Релиз GTA VI", "Давно ждал, уже завтра пойдем проходить игру с другом!"));
            second.Hobbies.Add(new Hobby("Предстоящий концерт Kanye West'a в Питере", "О боже! Покупаю билет, надеюсь, он приедет!"));

            var third = new Person("Ульяна");
            third.Hobbies.Add(new Hobby("Выход сериала 'Айда!'", "Ожидания не оправданы, досматривать не буду!"));

            eventTracker.AddPerson(first);
            eventTracker.AddPerson(second);
            eventTracker.AddPerson(third);

            string[] events = {"Выход нового iphone", "Выход сериала 'Айда!'", "Показ частей фильма 'Сумерки' в кино", "Релиз GTA VI",
                "Черная пятница на маркетплейсах", "Релиз нового альбома Вани Дмитриенко:("};

            Console.WriteLine("Выберите номер события из списка:");

            for (int i = 0; i < events.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {events[i]}");
            }

            if (int.TryParse(Console.ReadLine(), out var number) && number > 0 && number <= events.Length)
            {
                var selected = events[number - 1];
                eventTracker.TriggerEvent(selected);
            }
            else
            {
                Console.WriteLine("Ошибка: вы ввели неправильное число");
            }

            Console.ReadKey();
        }

        #endregion
    }
}