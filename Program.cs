using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Practicum_3
{
    // Класс для всех сотрудников
    abstract class Employee
    {
        public string Name { get; set; }

        public Employee(string name)
        {
            Name = name;
        }

        public abstract void Work();
    }

    // Директор
    class Director : Employee
    {
        public Director(string name) : base(name) { }

        public override void Work()
        {
            Console.WriteLine($"{Name} (Директор): управляю магазином и принимаю решения.");
        }

        public void ReceiveReport()
        {
            Console.WriteLine($"{Name} (Директор): получил отчёт от зам. директора и утвердил его.");
        }
    }

    // Зам. директора
    class DeputyDirector : Employee
    {
        public DeputyDirector(string name) : base(name) { }

        public override void Work()
        {
            Console.WriteLine($"{Name} (Зам. директора): контролирую сотрудников и составляю отчёты.");
        }

        public void MakeReport(Director director)
        {
            Console.WriteLine($"{Name} (Зам. директора): составил отчёт и передал директору.");
            director.ReceiveReport();
        }
    }

    // Зав. складом
    class WarehouseManager : Employee
    {
        // Поле
        public WarehouseManager(string name) : base(name) { }

        // Метод
        public override void Work()
        {
            Console.WriteLine($"{Name} (Зав. складом): проверяю поступления на склад (закупки).");

            DbManager db = new DbManager();
            var purchases = db.GetPurchasedBooks();

            if (purchases.Count == 0)
            {
                Console.WriteLine("На складе нет данных о закупках.");
                return;
            }

            PrintPurchases(purchases);
        }

        //Метод для форматированного вывода закупок
        private void PrintPurchases(List<Purchase> purchases)
        {
            Console.WriteLine("\n=== Поступления на склад (закупки) ===");
            Console.WriteLine($"{"№",-3} {"Название книги",-35} {"Кол-во",-8} {"Цена закупки",-13} {"Поставщик",-20} {"Дата"}");
            Console.WriteLine(new string('-', 105));

            for (int i = 0; i < purchases.Count; i++)
            {
                var p = purchases[i];
                string supplier = string.IsNullOrEmpty(p.Supplier) ? "Не указан" : p.Supplier;
                string date = p.PurchaseDate == DateTime.MinValue ? "—" : p.PurchaseDate.ToString("yyyy-MM-dd");

                Console.WriteLine($"{i + 1,-3} {p.BookTitle,-35} {p.Quantity,-8} {p.PurchasePrice,-13} {supplier,-20} {date}");
            }

            Console.WriteLine(new string('-', 105));
            Console.WriteLine($"Итого: {purchases.Count} поступлений.");
        }
    }

    // Бухгалтер
    class Accountant : Employee
    {
        public Accountant(string name) : base(name) { }

        public override void Work()
        {
            Console.WriteLine($"{Name} (Бухгалтер): веду учёт доходов и расходов магазина.");
        }
    }

    // Консультант
    class Consultant : Employee
    {
        private static readonly string[] Genres = { "Роман", "Учебник", "Детская литература" };
        public Consultant(string name) : base(name) { }

        public override void Work()
        {
            Console.WriteLine($"{Name} (Консультант): Здравствуйте! Я помогу выбрать книгу.");
            Console.WriteLine("Выберите жанр:");
            Console.WriteLine("1 - Роман");
            Console.WriteLine("2 - Учебник");
            Console.WriteLine("3 - Детская литература");
            Console.Write("Ваш выбор: ");

            string genreChoice = Console.ReadLine();
            var sw = System.Diagnostics.Stopwatch.StartNew();

            //замена switch на if для быстрой обработки
            if (!int.TryParse(genreChoice, out int choice) || choice < 1 || choice > 3)
            {
                Console.WriteLine("Жанр не распознан.");
                sw.Stop();
                Console.WriteLine($"Время выбора жанра: {sw.ElapsedMilliseconds} мс");
                return;
            }

            string genre = Genres[choice - 1];

            sw.Stop();
            Console.WriteLine($"Время выбора жанра: {sw.ElapsedMilliseconds} мс");

            DbManager db = new DbManager();
            var books = db.GetBooksByGenre(genre);

            if (books.Count == 0)
            {
                Console.WriteLine("Книг данного жанра нет в базе.");
                return;
            }

            Console.WriteLine($"\nЖанр: {genre}");
            for (int i = 0; i < books.Count; i++)
            {
                Console.WriteLine($"{i + 1} - {books[i].Title} ({books[i].Price} руб.)");
            }

            Console.Write("Выберите книгу: ");
            if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= books.Count)
            {
                string selectedBook = books[index - 1].Title;
                int price = books[index - 1].Price;

                Console.WriteLine($"Вы выбрали книгу: {selectedBook}, цена {price} руб.");
                Console.WriteLine("Я направляю вас к кассиру...");

                Cashier cashier = new Cashier("Ольга Николаева");
                cashier.SellBook(selectedBook, price);
            }
            else
            {
                Console.WriteLine("Неверный выбор книги.");
            }
        }
        // Метод для вывода списка книг и передачи выбранной кассиру
        private void ShowBooks(string genre, string[] books, int[] prices)
        {
            Console.WriteLine($"\nЖанр: {genre}");
            for (int i = 0; i < books.Length; i++)
            {
                Console.WriteLine($"{i + 1} - {books[i]} ({prices[i]} руб.)");
            }

            Console.Write("Выберите книгу: ");
            string bookChoice = Console.ReadLine();
            int index;

            if (int.TryParse(bookChoice, out index) && index > 0 && index <= books.Length)
            {
                string selectedBook = books[index - 1];
                int price = prices[index - 1];

                Console.WriteLine($"Вы выбрали книгу: {selectedBook}, цена {price} руб.");
                Console.WriteLine("Я направляю вас к кассиру...");

                // Передаю клиента кассиру
                Cashier cashier = new Cashier("Ольга Николаева");
                cashier.SellBook(selectedBook, price);
            }
            else
            {
                Console.WriteLine("Неверный выбор книги.");
            }
        }
    }

    // Кассир
    class Cashier : Employee
    {
        public Cashier(string name) : base(name) { }

        public override void Work()
        {
            Console.WriteLine($"{Name} (Кассир): Готова к работе!");
        }

       
        public void SellBook(string book, int price)
        {
            Console.WriteLine($"{Name} (Кассир): Вы купили книгу \"{book}\" за {price} руб.");
            Console.WriteLine("Оплата принята. Спасибо за покупку!");

            
            DbManager db = new DbManager();
            db.SaveSale(book, price, Name);

            Console.Write("Хотите вернуться в меню? (да/нет): ");
            string answer = Console.ReadLine()?.ToLower();

            if (answer != "да")
            {
                Console.WriteLine("Спасибо, что посетили магазин!");
                Environment.Exit(0);
            }
        }
    }

    class DbManager
    {
        private readonly string connectionString =
            "Server=localhost;Database=BookStore;Trusted_Connection=True;TrustServerCertificate=True;";

        //Получение книг по жанру
        public List<(string Title, int Price)> GetBooksByGenre(string genre)
        {
            var books = new List<(string, int)>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT Title, Price FROM Books WHERE Genre = @Genre";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Genre", genre);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string title = reader["Title"].ToString();
                            int price = Convert.ToInt32(reader["Price"]);
                            books.Add((title, price));
                        }
                    }
                }
            }

            return books;
        }

        //Сохранение покупки
        public void SaveSale(string bookTitle, int price, string cashierName)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "INSERT INTO Sales (BookTitle, Price, CashierName) VALUES (@BookTitle, @Price, @CashierName)";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@BookTitle", bookTitle);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@CashierName", cashierName);

                    cmd.ExecuteNonQuery();
                }
            }

            Console.WriteLine("Продажа успешно сохранена в базе данных.");
        }
        public List<Purchase> GetPurchasedBooks()
        {
            var purchases = new List<Purchase>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT BookTitle, Quantity, PurchasePrice, Supplier, PurchaseDate FROM Purchases ORDER BY PurchaseDate DESC";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string title = reader["BookTitle"].ToString();
                        int quantity = Convert.ToInt32(reader["Quantity"]);
                        int price = Convert.ToInt32(reader["PurchasePrice"]);
                        string supplier = reader["Supplier"] == DBNull.Value ? null : reader["Supplier"].ToString();
                        DateTime date = reader["PurchaseDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["PurchaseDate"]);

                        purchases.Add(new Purchase
                        {
                            BookTitle = title,
                            Quantity = quantity,
                            PurchasePrice = price,
                            Supplier = supplier,
                            PurchaseDate = date
                        });
                    }
                }
            }

            return purchases;
        }
    }

    public class Purchase
    {
        public string BookTitle { get; set; }
        public int Quantity { get; set; }
        public int PurchasePrice { get; set; }
        public string Supplier { get; set; }
        public DateTime PurchaseDate { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            bool work = true;

            // Создаю сотрудников (экземпляры)
            Director director = new Director("Иван Иванов");
            DeputyDirector deputy = new DeputyDirector("Петр Петров");
            WarehouseManager warehouse = new WarehouseManager("Анна Смирнова");
            Accountant accountant = new Accountant("Сергей Кузнецов");
            Consultant consultant = new Consultant("Мария Иванова");
            Cashier cashier = new Cashier("Ольга Николаева");

            while (work)
            {
                Console.WriteLine("\n=== Книжный магазин ===");
                Console.WriteLine("Выберите сотрудника:");
                Console.WriteLine("1 - Директор");
                Console.WriteLine("2 - Зам. директора");
                Console.WriteLine("3 - Зав. складом");
                Console.WriteLine("4 - Бухгалтер");
                Console.WriteLine("5 - Консультант");
                Console.WriteLine("6 - Кассир");
                Console.WriteLine("0 - Выход");
                Console.Write("Ваш выбор: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        director.Work();
                        break;
                    case "2":
                        deputy.Work();
                        deputy.MakeReport(director);
                        break;
                    case "3":
                        warehouse.Work();
                        break;
                    case "4":
                        accountant.Work();
                        break;
                    case "5":
                        consultant.Work();
                        break;
                    case "6":
                        cashier.Work();
                        break;
                    case "0":
                        work = false;
                        Console.WriteLine("Рабочий день завершён.");
                        break;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }
            }
            Console.ReadKey();
        }

    }
}
