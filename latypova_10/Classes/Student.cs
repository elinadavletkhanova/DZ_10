namespace latypova_10.Classes
{
    public class Student
    {
        public string Name { get; set; }
        public string Group { get; set; }
        public bool IsVolunteer { get; set; }

        public Student(string name, string group, bool isVolunteer)
        {
            Name = name;
            Group = group;
            IsVolunteer = isVolunteer;
        }
    }
}