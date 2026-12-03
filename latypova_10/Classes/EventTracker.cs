using System;

namespace latypova_10.Classes
{
    public class EventTracker
    {
        /// <summary>
        /// Делегат для обработки уведомлений о наступлении нового события
        /// </summary>
        /// <param name="eventName">Название события</param>
        /// <param name="eventTracker">Экзмепляр трекера событий для фиксирования реакции</param>
        public delegate void EventNotification(string eventName, EventTracker eventTracker);

        /// <summary>
        /// Событие, возникающее при появлении нового события для рассылки подписчикам
        /// </summary>
        public event EventNotification OnNewEvent;
        private bool _isReacted;

        /// <summary>
        /// Подписывает человека на получение уведомлений о новых событиях
        /// </summary>
        /// <param name="person">Экземпляр класса человек, который будет являться подписчиком</param>
        public void AddPerson(Person person)
        {
            OnNewEvent += person.TriggerOnEvent;
        }

        /// <summary>
        /// Фиксирует факт реакции подписчика на событие
        /// </summary>
        public void MarkReaction()
        {
            _isReacted = true;
        }

        /// <summary>
        /// Запускает рассылку события по всем подписчикам и проверяет наличие отклика
        /// </summary>
        /// <param name="eventName">Название события</param>
        public void TriggerEvent(string eventName)
        {
            Console.WriteLine($"\nОбъявлено новое событие: '{eventName}'");
            _isReacted = false;

            OnNewEvent?.Invoke(eventName, this);

            if (!_isReacted)
            {
                Console.WriteLine("Никто не заинтересован данным событием");
            }
        }
    }
}