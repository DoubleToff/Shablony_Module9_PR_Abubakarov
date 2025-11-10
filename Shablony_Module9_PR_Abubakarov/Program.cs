using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelAndOrganizationDemo
{
    #region Hotel Subsystems

    public class Room
    {
        public int Number { get; }
        public string Type { get; }
        public bool IsBooked { get; set; }
        public Room(int number, string type)
        {
            Number = number;
            Type = type;
            IsBooked = false;
        }
    }

    public class RoomBookingSystem
    {
        private readonly List<Room> rooms = new List<Room>();

        public RoomBookingSystem()
        {
            rooms.Add(new Room(301, "Single"));
            rooms.Add(new Room(302, "Single"));
            rooms.Add(new Room(303, "Single"));
            rooms.Add(new Room(304, "Double"));
            rooms.Add(new Room(305, "Double"));
            rooms.Add(new Room(306, "Double"));
            rooms.Add(new Room(307, "Suite"));
            rooms.Add(new Room(308, "Suite"));
            rooms.Add(new Room(309, "Presidential"));
        }

        public Room? BookRoom(string requestedType)
        {
            var room = rooms.FirstOrDefault(r => r.Type.Equals(requestedType, StringComparison.OrdinalIgnoreCase) && !r.IsBooked);
            if (room != null)
            {
                room.IsBooked = true;
                Console.WriteLine($"[RoomBooking] Номер {room.Number} ({room.Type}) забронирован.");
                return room;
            }
            Console.WriteLine($"[RoomBooking] Нет доступных номеров типа {requestedType}.");
            return null;
        }

        public bool CancelBooking(int roomNumber)
        {
            var room = rooms.FirstOrDefault(r => r.Number == roomNumber && r.IsBooked);
            if (room != null)
            {
                room.IsBooked = false;
                Console.WriteLine($"[RoomBooking] Бронирование номера {room.Number} отменено.");
                return true;
            }
            Console.WriteLine($"[RoomBooking] Нельзя отменить: номер {roomNumber} не найден или не забронирован.");
            return false;
        }

        public bool IsAvailable(int roomNumber)
        {
            var room = rooms.FirstOrDefault(r => r.Number == roomNumber);
            return room != null && !room.IsBooked;
        }
    }

    public class RestaurantSystem
    {
        public bool ReserveTable(string dateTime, int guests)
        {
            Console.WriteLine($"[Restaurant] Стол зарезервирован на {dateTime} для {guests} гостей.");
            return true;
        }

        public bool OrderFood(int roomNumber, List<string> dishes)
        {
            Console.WriteLine($"[Restaurant] Заказ еды для номера {roomNumber}: {string.Join(", ", dishes)}.");
            return true;
        }

        public bool CancelTable(string dateTime, int guests)
        {
            Console.WriteLine($"[Restaurant] Резервация на {dateTime} для {guests} гостей отменена.");
            return true;
        }
    }

    public class EventManagementSystem
    {
        public bool BookHall(string hallName, string date)
        {
            Console.WriteLine($"[Event] Забронирован зал '{hallName}' на {date}.");
            return true;
        }

        public bool OrderEquipment(string equipmentList)
        {
            Console.WriteLine($"[Event] Заказано оборудование: {equipmentList}.");
            return true;
        }

        public bool CancelEvent(string hallName, string date)
        {
            Console.WriteLine($"[Event] Мероприятие в зале '{hallName}' на {date} отменено.");
            return true;
        }
    }

    public class CleaningService
    {
        private readonly Dictionary<int, List<string>> schedule = new Dictionary<int, List<string>>();

        public bool ScheduleCleaning(int roomNumber, string dateTime)
        {
            if (!schedule.ContainsKey(roomNumber)) schedule[roomNumber] = new List<string>();
            schedule[roomNumber].Add(dateTime);
            Console.WriteLine($"[Cleaning] Уборка для номера {roomNumber} запланирована на {dateTime}.");
            return true;
        }

        public bool PerformCleaning(int roomNumber)
        {
            if (!schedule.ContainsKey(roomNumber) || schedule[roomNumber].Count == 0)
            {
                Console.WriteLine($"[Cleaning] Нет запланированных уборок для номера {roomNumber}.");
                return false;
            }
            var dt = schedule[roomNumber].First();
            schedule[roomNumber].RemoveAt(0);
            Console.WriteLine($"[Cleaning] Выполнена уборка номера {roomNumber} ({dt}).");
            return true;
        }

        public bool CancelCleaning(int roomNumber, string dateTime)
        {
            if (schedule.ContainsKey(roomNumber) && schedule[roomNumber].Remove(dateTime))
            {
                Console.WriteLine($"[Cleaning] Уборка для номера {roomNumber} на {dateTime} отменена.");
                return true;
            }
            Console.WriteLine($"[Cleaning] Не удалось отменить уборку: запись не найдена.");
            return false;
        }
    }

    public class TaxiService
    {
        public bool OrderTaxi(string pickupAddress, string time)
        {
            Console.WriteLine($"[Taxi] Такси вызвано по адресу '{pickupAddress}' на {time}.");
            return true;
        }
    }

    #endregion

    #region HotelFacade

    public class HotelFacade
    {
        private readonly RoomBookingSystem rooms;
        private readonly RestaurantSystem restaurant;
        private readonly EventManagementSystem events;
        private readonly CleaningService cleaning;
        private readonly TaxiService taxi;

        public HotelFacade(RoomBookingSystem rooms, RestaurantSystem restaurant, EventManagementSystem events, CleaningService cleaning, TaxiService taxi)
        {
            this.rooms = rooms;
            this.restaurant = restaurant;
            this.events = events;
            this.cleaning = cleaning;
            this.taxi = taxi;
        }

        public Room? BookRoomWithServices(string roomType, List<string>? dishes = null, string? cleaningTime = null)
        {
            var room = rooms.BookRoom(roomType);
            if (room == null) return null;

            if (dishes != null && dishes.Count > 0)
                restaurant.OrderFood(room.Number, dishes);

            if (!string.IsNullOrEmpty(cleaningTime))
                cleaning.ScheduleCleaning(room.Number, cleaningTime);

            return room;
        }

        public bool OrganizeEvent(string hallName, string date, List<int>? participantRoomNumbers = null, string? equipment = null)
        {
            events.BookHall(hallName, date);
            if (!string.IsNullOrEmpty(equipment))
                events.OrderEquipment(equipment);

            if (participantRoomNumbers != null)
            {
                foreach (var rn in participantRoomNumbers)
                {
                    Console.WriteLine($"[HotelFacade] Проверка доступности номера {rn} для участников...");
                }
            }

            return true;
        }

        public bool BookTableWithTaxi(string dateTime, int guests, string pickupAddress, string taxiTime)
        {
            restaurant.ReserveTable(dateTime, guests);
            taxi.OrderTaxi(pickupAddress, taxiTime);
            return true;
        }

        public bool CancelRoomBooking(int roomNumber)
        {
            return rooms.CancelBooking(roomNumber);
        }

        public bool CancelEvent(string hallName, string date)
        {
            return events.CancelEvent(hallName, date);
        }

        public bool CancelTableReservation(string dateTime, int guests)
        {
            return restaurant.CancelTable(dateTime, guests);
        }

        public bool RequestCleaning(int roomNumber, string dateTime)
        {
            return cleaning.ScheduleCleaning(roomNumber, dateTime);
        }

        public bool PerformCleaningNow(int roomNumber)
        {
            return cleaning.PerformCleaning(roomNumber);
        }

        public bool CancelCleaning(int roomNumber, string dateTime)
        {
            return cleaning.CancelCleaning(roomNumber, dateTime);
        }
    }

    #endregion

    #region Composite Organization

    public abstract class OrganizationComponent
    {
        public string Name { get; protected set; }
        protected OrganizationComponent(string name) { Name = name; }

        public virtual void Add(OrganizationComponent component) => throw new NotSupportedException();
        public virtual void Remove(OrganizationComponent component) => throw new NotSupportedException();

        public abstract decimal GetBudget();
        public abstract int GetHeadCount();
        public abstract void Display(string indent = "");
        public virtual OrganizationComponent? FindByName(string name)
        {
            if (Name.Equals(name, StringComparison.OrdinalIgnoreCase)) return this;
            return null;
        }
        public virtual bool ChangeSalary(decimal newSalary) => false;
        public virtual List<Employee> GetAllEmployees() => new List<Employee>();
    }

    public class Employee : OrganizationComponent
    {
        public string Position { get; private set; }
        public decimal Salary { get; private set; }
        public bool IsContractor { get; private set; } = false;

        public Employee(string name, string position, decimal salary, bool isContractor = false) : base(name)
        {
            Position = position;
            Salary = salary;
            IsContractor = isContractor;
        }

        public override decimal GetBudget() => IsContractor ? 0m : Salary;
        public override int GetHeadCount() => 1;
        public override void Display(string indent = "")
        {
            string contractorTag = IsContractor ? " (Contractor)" : "";
            Console.WriteLine($"{indent}- {Name}{contractorTag}, {Position}, Зарплата: {Salary:N0}");
        }
        public override bool ChangeSalary(decimal newSalary)
        {
            Salary = newSalary;
            return true;
        }
        public override List<Employee> GetAllEmployees() => new List<Employee> { this };
    }

    public class Department : OrganizationComponent
    {
        private readonly List<OrganizationComponent> children = new List<OrganizationComponent>();

        public Department(string name) : base(name) { }

        public override void Add(OrganizationComponent component) => children.Add(component);
        public override void Remove(OrganizationComponent component) => children.Remove(component);

        public override decimal GetBudget() => children.Sum(c => c.GetBudget());
        public override int GetHeadCount() => children.Sum(c => c.GetHeadCount());

        public override void Display(string indent = "")
        {
            Console.WriteLine($"{indent}+ Отдел: {Name} | Бюджет: {GetBudget():N0} | Сотрудников: {GetHeadCount()}");
            foreach (var c in children)
                c.Display(indent + "    ");
        }

        public override OrganizationComponent? FindByName(string name)
        {
            if (Name.Equals(name, StringComparison.OrdinalIgnoreCase)) return this;
            foreach (var c in children)
            {
                var found = c.FindByName(name);
                if (found != null) return found;
            }
            return null;
        }

        public override List<Employee> GetAllEmployees()
        {
            var list = new List<Employee>();
            foreach (var c in children)
                list.AddRange(c.GetAllEmployees());
            return list;
        }
    }

    #endregion

    class Program
    {
        static void Main()
        {
            var hotel = new HotelFacade(
                new RoomBookingSystem(),
                new RestaurantSystem(),
                new EventManagementSystem(),
                new CleaningService(),
                new TaxiService()
            );

            var dishes = new List<string> { "Стейк", "Салат Цезарь", "Чай" };
            var room = hotel.BookRoomWithServices("Double", dishes, "2025-11-12 09:00");
            if (room != null)
                Console.WriteLine($"Клиент получил номер {room.Number}");

            hotel.OrganizeEvent("Holiday INC", "2025-12-01", new List<int> { 305, 306 }, "Микрофоны, проектор");
            hotel.BookTableWithTaxi("2025-11-15 20:00", 3, "Hotel Lobby", "2025-11-15 19:50");
            hotel.RequestCleaning(304, "2025-11-13 08:00");
            hotel.PerformCleaningNow(304);

            var headOffice = new Department("Главный офис");
            var frontDesk = new Department("Администрация");
            var housekeeping = new Department("Служба уборки");
            var kitchen = new Department("Кухня");

            frontDesk.Add(new Employee("Алиса Султанова", "Менеджер ресепшена", 480_000));
            frontDesk.Add(new Employee("Дамир Ахметов", "Портье", 320_000));
            frontDesk.Add(new Employee("Карина Исабек", "Контрактор IT-поддержки", 250_000, true));

            housekeeping.Add(new Employee("Ерлан Кайратов", "Старший уборщик", 280_000));
            housekeeping.Add(new Employee("Жанна Турсын", "Уборщица", 220_000));
            housekeeping.Add(new Employee("Роза Садыкова", "Контрактор уборки", 180_000, true));

            kitchen.Add(new Employee("Сергей Иванов", "Шеф-повар", 600_000));
            kitchen.Add(new Employee("Алия Нуртаева", "Су-шеф", 420_000));
            kitchen.Add(new Employee("Марат Тлеубаев", "Повар горячего цеха", 350_000));

            headOffice.Add(frontDesk);
            headOffice.Add(housekeeping);
            headOffice.Add(kitchen);

            headOffice.Display();

            Console.WriteLine($"\nОбщий бюджет компании: {headOffice.GetBudget():N0}");
            Console.WriteLine($"Общее количество сотрудников (включая контракторов): {headOffice.GetHeadCount()}");

            var found = headOffice.FindByName("Сергей Иванов");
            if (found != null)
            {
                Console.WriteLine("\nНайден сотрудник:");
                found.Display("  ");
            }

            var alice = headOffice.FindByName("Алиса Султанова") as Employee;
            alice?.ChangeSalary(500_000);

            Console.WriteLine("\nПосле повышения зарплаты Алисы:");
            headOffice.Display();

            Console.WriteLine("\nСписок всех сотрудников кухни:");
            foreach (var emp in kitchen.GetAllEmployees())
                Console.WriteLine($" - {emp.Name} {(emp.IsContractor ? "(Contractor)" : "")}");
        }
    }
}
