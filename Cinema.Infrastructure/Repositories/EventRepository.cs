using Cinema.Domain.Models;

namespace Cinema.Infrastructure.Repositories
{
    internal class EventRepository
    {
        private readonly string _path = "C:\\Users\\student\\Desktop\\cinemaa\\Cinema.Infrastructure\\Data\\Event.txt";


        public void AddEvent(Event eventItem)
        {
            int maxId = GetAllEvents().Any() ? GetAllEvents().Max(x => x.Id) : 0;

            eventItem.Id = maxId + 1;

            File.AppendAllLines(_path, [eventItem.ToString()]);
        }

        public List<Event> GetAllEvents()
        {
            List<Event> events = new();

            var lines = File.ReadAllLines(_path);

            foreach (var item in lines)
            {
                var parts = item.Split("|");

                Event eventItem = new();

                eventItem.Id = int.Parse(parts[0]);
                eventItem.Name = parts[1];
                eventItem.Date = DateTime.Parse(parts[2]);
                eventItem.HallId = parts[3];

                events.Add(eventItem);
            }

            return events;
        }

        public Event GetEventById(int id)
        {
            var events = GetAllEvents();

            return events.FirstOrDefault(e => e.Id == id);
        }

        public void UpdateEvent(Event eventItem)
        {
            var events = GetAllEvents();

            var existingEvent = events.FirstOrDefault(e => e.Id == eventItem.Id);

            if (existingEvent == null)
                return;

            existingEvent.Name = eventItem.Name;
            existingEvent.Date = eventItem.Date;
            existingEvent.HallId = eventItem.HallId;

            File.WriteAllLines(_path, events.Select(e => e.ToString()));
        }

        public void DeleteEvent(int id)
        {
            var events = GetAllEvents();

            var eventToDelete = events.FirstOrDefault(e => e.Id == id);

            if (eventToDelete == null)
                return;

            events.Remove(eventToDelete);

            File.WriteAllLines(_path, events.Select(e => e.ToString()));
        }
    }
}
