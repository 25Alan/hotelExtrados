using hotelExtrados.Business.Services;
using hotelExtrados.Data.Models;
using System;

namespace hotelExtrados.Views
{
    public class MenuAap
    {
        private static Aap aap = new Aap();
        private Client client = new Client();
        private Book_details book_details = new Book_details();
        ConsoleKeyInfo option = new ConsoleKeyInfo();

        public MenuAap() { }

        public void MenuPrincipalAap()
        {
            aap.updateStatusRoom();

            Console.Clear();
            Console.Title = "AAP";
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("[1] - State of the rooms\n[2] - New client\n[3] - Book Room");
            option = Console.ReadKey();
            Console.WriteLine();
            if (option.Key == ConsoleKey.NumPad1 || option.Key == ConsoleKey.D1) StateoftheRooms();
            else if (option.Key == ConsoleKey.NumPad2 || option.Key == ConsoleKey.D2) newClient();
            else if (option.Key == ConsoleKey.NumPad3 || option.Key == ConsoleKey.D3) newBook();
        }

        private void StateoftheRooms()
        {
            Console.Title = "STATE OF THE ROOMS";
            Console.WriteLine("[1] - LIST ROOM - PROPERTIES\n[2] - ROOM STATUS LIST");
            option = Console.ReadKey();
            Console.WriteLine();
            if (option.Key == ConsoleKey.NumPad1 || option.Key == ConsoleKey.D1) aap.listRoomProperties();
            else if (option.Key == ConsoleKey.NumPad2 || option.Key == ConsoleKey.D2) aap.listRoomStatus();
        }

        public void newClient()
        {
            Console.Title = "REGISTER CLIENT";
            client.Dni_Client = readNumber("DNI:");
            Console.Write("NAME:");
            client.Name_Client = Console.ReadLine();
            Console.Write("SURNAME:");
            client.Surname_Client = Console.ReadLine();
            Console.Write("EMAIL: ");
            client.Email_Client = Console.ReadLine();

            aap.newClient(client);
        }

        public void newBook()
        {
            Console.Title = "NEW BOOK";

            Room room = aap.selectRoom(readNumber("SELECT ROOM: "));
            if (room == null)
            {
                Console.WriteLine("The room does not exist");
                return;
            }
            if (room.Status_Room != "Disponible")
            {
                Console.WriteLine("The room is not available");
                return;
            }

            int dni_Client = aap.selectClient(readNumber("SELECT CLIENT (DNI): "));
            if (dni_Client == 0)
            {
                Console.WriteLine("The client does not exist");
                return;
            }

            book_details.Until_Date = readFutureDate("UNTIL DATE (yyyy-mm-dd hh:mm:ss): ");
            book_details.Since_Date = DateTime.Now;

            if (!aap.newBook(room.Id_Room, dni_Client)) return;
            aap.newBookDetails(book_details);
            aap.changeStatusRoom(room.Number_Room);
        }

        /// <summary>
        /// Ask for a number until the input is valid
        /// </summary>
        private int readNumber(string message)
        {
            int number;
            Console.Write(message);
            while (!int.TryParse(Console.ReadLine(), out number))
                Console.Write($"Enter a valid number\n{message}");
            return number;
        }

        /// <summary>
        /// Ask for a date until the input is valid and later than now
        /// </summary>
        private DateTime readFutureDate(string message)
        {
            DateTime date;
            Console.Write(message);
            while (!DateTime.TryParse(Console.ReadLine(), out date) || date <= DateTime.Now)
                Console.Write($"Enter a valid date later than now\n{message}");
            return date;
        }
    }
}
