using System;

namespace tumakov_11.Classes
{
    public class BookContainer
    {
        public delegate int BookComparer (Book book1, Book book2);
        private Book[] _books;

        public BookContainer(Book[] books)
        {
            _books = books;
        }

        /// <summary>
        /// Сортирует массив книг пузырьком с использованием делегата
        /// </summary>
        /// <param name="comparer">Делегат, который определяет, каким образом сравниваются книги</param>
        public void Sort(BookComparer comparer)
        {
            for (int i = 0; i < _books.Length; i++)
            {
                for (int j = 0; j < _books.Length - i - 1; j++)
                {
                    if (comparer(_books[j], _books[j + 1]) > 0) //это значит, что первая книга идет позже второй, надо переставить
                    {
                        var temp = _books[j];
                        _books[j] = _books[j + 1];
                        _books[j + 1] = temp;
                    }
                }
            }
        }

        /// <summary>
        /// Сравнивает две книги по названию
        /// </summary>
        /// <param name="book1">Первая книга</param>
        /// <param name="book2">Вторая книга</param>
        /// <returns>Возвращает отрицательное число, если первая книга идет раньше, ноль, если названия равны, положительное, если первая книга идет позже</returns>
        public static int ComparerByTitle(Book book1, Book book2)
            => string.Compare(book1.Title.ToLower(), book2.Title.ToLower());

        /// <summary>
        /// Сравнивает две книги по автору
        /// </summary>
        /// <param name="book1">Первая книга</param>
        /// <param name="book2">Вторая книга</param>
        /// <returns>Возвращает отрицательное число, если автор первой книги идет раньше, ноль, если авторы равны, положительное, если первая книга идет позже</returns>
        public static int ComparerByAuthor(Book book1, Book book2)
            => string.Compare(book1.Author.ToLower(), book2.Author.ToLower());

        /// <summary>
        /// Сравнивает две книги по издательству
        /// </summary>
        /// <param name="book1">Первая книга</param>
        /// <param name="book2">Вторая книга</param>
        /// <returns>Возвращает отрицательное число, если изд-во первой книги идет раньше, ноль, если изд-ва равны, положительное, если первая книга идет позже</returns>
        public static int ComparerByPublisher(Book book1, Book book2)
            => string.Compare(book1.Publisher.ToLower(), book2.Publisher.ToLower());

        /// <summary>
        /// Выводит информацию о всех книгах на экран
        /// </summary>
        public void Print()
        {
            foreach(var book in _books)
            {
                Console.WriteLine(book.ToString());
            }

            Console.WriteLine();
        }
    }
}