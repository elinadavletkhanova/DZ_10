namespace tumakov_11.Classes
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string Publisher { get; set; }

        public Book(string title, string author, string publisher)
        {
            Title = title;
            Author = author;
            Publisher = publisher;
        }

        /// <summary>
        /// Возвращает строковое представление информации о книге
        /// </summary>
        /// <returns>Строка с названием, автором и издательством книги</returns>
        public override string ToString()
        {
            return $"'{Title}' - {Author} (издательство - {Publisher})";
        }
    }
}