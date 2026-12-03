using System;
using System.Collections.Generic;
using System.IO;

namespace latypova_10.Classes
{
    public class EventManager
    {
        private List<Student> _students = new List<Student>();
        private List<Event> _events = new List<Event>();
        private static Random random = new Random();

        /// <summary>
        /// Загружает список студентов из текстового файла
        /// </summary>
        /// <param name="filePath">Путь к файлу со студентами</param>
        /// <exception cref="FileNotFoundException"></exception>
        /// <exception cref="FormatException"></exception>
        public void StudentsFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Файл не был найден, проверьте папку или путь к файлу");
            }

            var lines = File.ReadAllLines(filePath);
            
            foreach (var line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    var parts = line.Split(';');

                    if (parts.Length != 3 || !bool.TryParse(parts[2], out var isVolunteer))
                    {
                        throw new FormatException($"В строке '{line}' введен неверный формат");
                    }

                    _students.Add(new Student(parts[0].Trim(), parts[1].Trim(), isVolunteer));
                }
            }
        }

        /// <summary>
        /// Загружает историю о предыдущих мероприятиях и их участниках из файла
        /// </summary>
        /// <param name="filePath">Путь к файлу с мероприятиями</param>
        public void EventsFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return;
            }

            var lines = File.ReadAllLines(filePath);

            foreach (var line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    var parts = line.Split(';');

                    if (parts.Length >= 4 && DateTime.TryParse(parts[0], out var date))
                    {
                        var newEvent = new Event(parts[1].Trim(), date);

                        for (int i = 2; i < parts.Length - 1; i += 2)
                        {
                            foreach (var student in _students)
                            {
                                if (student.Name == parts[i].Trim())
                                {
                                    newEvent.Participants.Add(student);
                                    break;
                                }
                            }
                        }

                        _events.Add(newEvent);
                    }
                }
            }
        }

        /// <summary>
        /// Проводит розыгрыш на участие в мероприятии среди студентов с учетом наличия активистов, лимитов на группу, а также с учетом последних 3 мероприятий. 
        /// После данные сохраняются в файл с мероприятиями
        /// </summary>
        /// <param name="eventName">Название мероприятия/розыгрыша</param>
        /// <param name="date">Дата проведения мероприятия/розыгрыша</param>
        /// <param name="studentsNeeded">Количество студентов, которые нужны на мероприятие</param>
        /// <param name="maxGroup">Максимальное количество людей от группы</param>
        /// <param name="filePath">Путь к файлу для записи результатов выбора студентов к мероприятию</param>
        /// <exception cref="Exception"></exception>
        public void HoldingAnEvent(string eventName, DateTime date, int studentsNeeded, int maxGroup, string filePath)
        {
            var groups = new List<string>();
            var selected = new List<Student>();
            var recentParticipants = new List<Student>();
            var candidates = new List<Student>();
            var newEvent = new Event(eventName, date);

            foreach (var student in _students)
            {
                if (!groups.Contains(student.Group))
                {
                    groups.Add(student.Group);
                }
            }

            if (groups.Count < 2)
            {
                throw new Exception("Для розыгрыша нужно минимум по две группы");
            }

            foreach (var student in _students)
            {
                if (studentsNeeded <= selected.Count)
                {
                    break;
                }

                if (student.IsVolunteer)
                {
                    var countGroup = 0;

                    foreach (var select in selected)
                    {
                        if (select.Group == student.Group)
                        {
                            countGroup++;
                        }
                    }

                    if (countGroup < maxGroup)
                    {
                        selected.Add(student);
                    }
                }
            }

            var checkedEvents = 0;

            for (int i = _events.Count - 1; i >= 0; i--)
            {
                foreach (var participant in _events[i].Participants)
                {
                    recentParticipants.Add(participant);
                }

                checkedEvents++;

                if (checkedEvents == 3)
                {
                    break;
                }
            }

            foreach (var student in _students)
            {
                if (!selected.Contains(student))
                {
                    var tickets = recentParticipants.Contains(student) ? 1 : 3;

                    for (int i = 0; i < tickets; i++)
                    {
                        candidates.Add(student);
                    }
                }
            }

            for (int i = 0; i < candidates.Count; i++)
            {
                var j = random.Next(i, candidates.Count);

                var temp = candidates[i];
                candidates[i] = candidates[j];
                candidates[j] = temp;
            }

            foreach (var candidate in candidates)
            {
                if (studentsNeeded <= selected.Count)
                {
                    break;
                }

                if (!selected.Contains(candidate))
                {
                    var countGroup = 0;

                    foreach (var select in selected)
                    {
                        if (select.Group == candidate.Group)
                        {
                            countGroup++;
                        }
                    }

                    if (countGroup < maxGroup)
                    {
                        selected.Add(candidate);
                    }
                }  
            }

            newEvent.Participants.AddRange(selected);
            _events.Add(newEvent);

            var text = $"{date:dd.MM.yyyy};{eventName}";

            foreach (var participant in newEvent.Participants)
            {
                text += $";{participant.Name};{participant.Group}";
            }

            File.AppendAllLines(filePath, new[] {text});

            Console.WriteLine($"Мероприятие '{eventName}' проведено");
        }
    }
}