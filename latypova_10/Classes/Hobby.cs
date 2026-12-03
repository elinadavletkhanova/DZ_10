namespace latypova_10.Classes
{
    public class Hobby
    {
        public string Name { get; set; }
        public string Reaction { get; set; }

        public Hobby(string name, string reaction)
        {
            Name = name;
            Reaction = reaction;
        }
    }
}