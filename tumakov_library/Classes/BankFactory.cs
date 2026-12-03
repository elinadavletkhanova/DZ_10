using System;
using System.Collections;
using tumakov_library.Enums;

namespace tumakov_library.Classes
{
    public class BankFactory
    {
        private Hashtable _accounts = new Hashtable();

        public long CreateAccount()
        {
            var account = new BankAccount();
            _accounts.Add(account.AccountNumber, account);
            return account.AccountNumber;
        }

        public long CreateAccount(decimal balance)
        {
            var account = new BankAccount(balance);
            _accounts.Add(account.AccountNumber, account);
            return account.AccountNumber;
        }

        public long CreateAccount(AccountType accountType)
        {
            var account = new BankAccount(accountType);
            _accounts.Add(account.AccountNumber, account);
            return account.AccountNumber;
        }

        public long CreateAccount(decimal balance, AccountType accountType)
        {
            var account = new BankAccount(balance, accountType);
            _accounts.Add(account.AccountNumber, account);
            return account.AccountNumber;
        }

        /// <summary>
        /// Удаляет счёт из хеш-таблицы по указанному номеру счета
        /// </summary>
        /// <param name="accountNumber">Номер счета</param>
        /// <returns>Строка с сообщением об успешном удалении счета</returns>
        /// <exception cref="ArgumentException"></exception>
        public string CloseAccount(long accountNumber)
        {
            if (!_accounts.ContainsKey(accountNumber))
            {
                throw new ArgumentException ($"Аккаунта с таким номером ({accountNumber}) не существует, счет невозможно удалить");
            }

            _accounts.Remove(accountNumber);

            return $"\nНомер аккаунта найден, счет {accountNumber} удален";
        }
        
        /// <summary>
        /// Находит и возвращает банковский аккаунт по указанному номеру счета
        /// </summary>
        /// <param name="accountNumber">Номер банковского аккаунта</param>
        /// <returns>Объект банковского счета</returns>
        /// <exception cref="ArgumentException"></exception>
        public BankAccount ShowAccount(long accountNumber)
        {
            if (!_accounts.ContainsKey(accountNumber))
            {
                throw new ArgumentException($"Счет {accountNumber} не найден");
            }
            return (BankAccount) _accounts[accountNumber];
        }
    }
}