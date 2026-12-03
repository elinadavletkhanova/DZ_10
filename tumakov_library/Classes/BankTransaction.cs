using System;

namespace tumakov_library.Classes
{
    public class BankTransaction
    {
        private readonly DateTime _transactionDate;
        private readonly decimal _amount;

        public BankTransaction(decimal amount)
        {
            _transactionDate = DateTime.Now;
            _amount = amount;
        }

        /// <summary>
        /// Выводит всю информацию о транзакции
        /// </summary>
        /// <returns>Строка с информацией о транзакции</returns>
        public string GetInfo()
        {
            return $"Дата: {_transactionDate}, сумма: {_amount} руб.";
        }
    }
}