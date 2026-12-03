using System;
using tumakov_11.Classes;
using tumakov_11.Enums;

namespace tumakov_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Exercise12_1();
            Exercise12_2();
            Homework12_1();
            Homework12_2();
        }

        #region Упражнение 12.1

        public static void Exercise12_1()
        {
            Console.WriteLine("Упражнение 12.1 - Переопределить у банковского счета операторы (==, !=) и методы (Equals, GetHashCode, ToString)");

            var firstAccount = new BankAccount(777m, AccountType.Deposit);
            var secondAccount = new BankAccount(777m, AccountType.Deposit);

            Console.WriteLine(firstAccount.ToString());
            Console.WriteLine(secondAccount.ToString());

            Console.WriteLine($"\nfirstAccount == secondAccount: {(firstAccount == secondAccount ? "банковские счета равны" : "банковские счета не равны")}");
            Console.WriteLine($"firstAccount != secondAccount: {(firstAccount != secondAccount ? "банковские счета не равны" : "банковские счета равны")}");

            Console.ReadKey();
        }

        #endregion

        #region Упражнение 12.2

        public static void Exercise12_2()
        {
            Console.WriteLine("\nУпражнение 12.2 - Создать класс рациональных чисел и переопределить операторы сравнения, арифметические, преобразования и другие");

            var first = new Rational(1, 2);
            var second = new Rational(2, 3);

            Console.WriteLine($"Первая дробь: {first.ToString()}");
            Console.WriteLine($"Вторая дробь: {second.ToString()}");

            Console.WriteLine($"first + second = {first + second}");
            Console.WriteLine($"first - second = {first - second}");
            Console.WriteLine($"first * second = {first * second}");
            Console.WriteLine($"first / second = {first / second}");

            Console.WriteLine($"first == second: {first == second}");
            Console.WriteLine($"first < second: {first < second}");

            Console.WriteLine($"++first = {++first}");

            Rational fromInt = 79;

            Console.WriteLine($"(int)first = {(int)first}");
            Console.WriteLine($"(float)second = {(float)second}");
            Console.WriteLine($"Неявное из int в Rational: {fromInt}");

            Console.ReadKey();
        }

        #endregion

        #region Домашнее задание 12.1

        public static void Homework12_1()
        {
            Console.WriteLine("\nДомашнее задание 12.1 - Создать класс комплексных чисел, реализовать операции сложения, умножения, вычитания, сравнения, переопределить методы");

            var first = new Complex(3, 4);
            var second = new Complex(2, -2);

            Console.WriteLine($"Первое комплексное число: {first.ToString()}");
            Console.WriteLine($"Второе комплексное число: {second.ToString()}");

            Console.WriteLine($"first + second = {first + second}");
            Console.WriteLine($"first - second = {first - second}");
            Console.WriteLine($"first * second = {first * second}");

            Console.WriteLine($"first == second: {first == second}");

            var third = new Complex(3, 4);

            Console.WriteLine($"Третье комплексное число: {third.ToString()}");
            Console.WriteLine($"first == third: {first == third}");

            Console.ReadKey();
        }

        #endregion

        #region Домашнее задание 12.2

        public static void Homework12_2()
        {
            Console.WriteLine("\nДомашнее задание 12.2 - Написать делегат для сортировки книг: по названию, по автору, по издательству");

            var books = new Book[]
            {
                new Book("Преступление и наказание", "Фёдор Достоевский", "Эксмо"),
                new Book("Станционный смотритель", "Александр Пушкин", "Азбука"),
                new Book("Война и мир", "Лев Толстой", "Эксмо"),
            };

            var container = new BookContainer(books);

            Console.WriteLine("Сортировка по названию книг:");

            container.Sort(BookContainer.ComparerByTitle);
            container.Print();

            Console.WriteLine("Сортировка по авторам книг:");

            container.Sort(BookContainer.ComparerByAuthor);
            container.Print();

            Console.WriteLine("Сортировка по издательству книг:");

            container.Sort(BookContainer.ComparerByPublisher);
            container.Print();

            Console.ReadKey();
        }

        #endregion
    }
}