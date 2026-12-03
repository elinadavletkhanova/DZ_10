using System;
using System.Collections.Generic;

namespace latypova_10.Classes
{
    public class Event
    {
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public List<Student> Participants { get; set; }

        public Event(string name, DateTime date)
        {
            Name = name;
            Date = date;
            Participants = new List<Student>();
        }
    }
}