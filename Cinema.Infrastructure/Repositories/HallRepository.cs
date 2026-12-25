using Cinema.Domain.Models;

namespace Cinema.Infrastructure.Repositories
{
    internal class HallRepository
    {
        private readonly string _path = "C:\\Users\\student\\Desktop\\cinemaa\\Cinema.Infrastructure\\Data\\Hall.txt";

        public void AddHall(Hall hall)
        {
            int maxId = GetAllHalls().Any() ? GetAllHalls().Max(x => x.Id) : 0;

            hall.Id = maxId + 1;

            File.AppendAllLines(_path, [hall.ToString()]);
        }

        public List<Hall> GetAllHalls()
        {
            List<Hall> halls = new();

            var lines = File.ReadAllLines(_path);

            foreach (var item in lines)
            {
                var parts = item.Split("|");

                Hall hall = new();

                hall.Id = int.Parse(parts[0]);
                hall.Name = parts[1];
                hall.Capacity = int.Parse(parts[2]);

                halls.Add(hall);
            }

            return halls;
        }

        public Hall GetHallById(int id)
        {
            var halls = GetAllHalls();

            return halls.FirstOrDefault(h => h.Id == id);
        }

        public void UpdateHall(Hall hall)
        {
            var halls = GetAllHalls();

            var existingHall = halls.FirstOrDefault(h => h.Id == hall.Id);

            if (existingHall == null)
                return;

            existingHall.Name = hall.Name;
            existingHall.Capacity = hall.Capacity;
            existingHall.Seats = hall.Seats;

            File.WriteAllLines(_path, halls.Select(h => h.ToString()));
        }

        public void DeleteHall(int id)
        {
            var halls = GetAllHalls();

            var hallToDelete = halls.FirstOrDefault(h => h.Id == id);

            if (hallToDelete == null)
                return;

            halls.Remove(hallToDelete);

            File.WriteAllLines(_path, halls.Select(h => h.ToString()));
        }

    }
}
