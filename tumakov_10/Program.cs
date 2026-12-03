using System;
using tumakov_library.Enums;
using tumakov_library.Classes;

namespace tumakov_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Exercise11_1();
            Homework11_1();
        }

        #region Упр. 11.1, 11.2

        public static void Exercise11_1()
        {
            Console.WriteLine("Упражнение 11.1 - Создать фабрику объектов класса банковский счёт");

            var bank = new BankFactory();

            var firstNumber = bank.CreateAccount(787m);
            var secondNumber = bank.CreateAccount(1001m, AccountType.Deposit);

            try
            {
                var firstAcc = bank.ShowAccount(firstNumber);
                var secondAcc = bank.ShowAccount(secondNumber);

                firstAcc.Print();
                secondAcc.Print();
                firstAcc.TransferMoney(secondAcc, 500m);
                firstAcc.WithdrawMoney(1000m);

                firstAcc.Dispose();
                secondAcc.Dispose();

                Console.WriteLine(bank.CloseAccount(secondNumber));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.ReadKey();
        }

        #endregion

        #region Дом. задание 11.1, 11.2

        public static void Homework11_1()
        {
            Console.WriteLine("\nДомашнее задание 11.1 - Создать фабрику объектов класса здание");

            var buildNumber1 = Creator.CreateBuild();
            var buildNumber2 = Creator.CreateBuild(15.5, 5, 34, 4);

            try
            {
                Building firstBuilding = Creator.ShowBuilding(buildNumber1);
                Building secondBuilding = Creator.ShowBuilding(buildNumber2);

                firstBuilding.Print();
                secondBuilding.Print();

                Console.WriteLine(Creator.DeleteBuild(buildNumber2));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.ReadKey();
        }

        #endregion
    }
}