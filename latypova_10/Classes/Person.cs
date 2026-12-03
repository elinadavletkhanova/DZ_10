using System;
using System.Collections.Generic;

namespace latypova_10.Classes
{
    public class Person
    {
        public string Name { get; set; }
        public List<Hobby> Hobbies { get; set; }

        public Person(string name)
        {
            Name = name;
            Hobbies = new List<Hobby>();
        }

        /// <summary>
        /// Обрабатывает наступление события, проверяет событие с хобби человека, выводит реакцию и уведомляет трекер
        /// </summary>
        /// <param name="eventName">Название события</param>
        /// <param name="eventTracker">Трекер событий для наличия реакции</param>
        public void TriggerOnEvent(string eventName, EventTracker eventTracker)
        {
            foreach (var hobby in Hobbies)
            {
                if (hobby.Name.Equals(eventName))
                {
                    Console.WriteLine($"{Name}: {hobby.Reaction}");
                    eventTracker.MarkReaction();
                    break;
                }
            }
        }
    }
}