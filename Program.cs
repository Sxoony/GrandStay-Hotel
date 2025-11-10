using System;
using System.Threading.Channels;

namespace GrandStay_Hotel
{
    internal class Program
    {
        
        static List<string> GuestRoom = new List<string>();

        static bool check = false;
        static int Input = 1;



        static List<string> RoomType = new List<string>();
        static List<int> Rooms = new List<int>();
        static List<DateTime> roomDate = new List<DateTime>();
        static List<int>roomNums = new List<int>();
        static List<string> roomInfo = new List<string>();
        static List<string>takenRoomDate = new List<string>();
        static string GuestName = "";
        static int RoomNum = 0;
        static string roomCode;
        static DateTime StartDate = default, targetDate = default, EndDate = default;
        static void Main(string[] args)
        {

            Rooms.Add(101);
            Rooms.Add(202);
            Rooms.Add(303);
            RoomType.Add("SINGLE");
            RoomType.Add("DOUBLE");
            RoomType.Add("SUITE");
            takenRoomDate.Add(RoomNum + ", " + StartDate + ", " + EndDate);


            while (Input > 0 && Input < 6)
            {
                Console.WriteLine("1. Book Room");
                Console.WriteLine("2. Check-in Guest");
                Console.WriteLine("3. Check-out Guest");
                Console.WriteLine("4. View Available Rooms");
                Console.WriteLine("5. View Reservation History");
                Console.WriteLine("6. Exit");
                Console.Write("Choose an option: ");
                Input = Convert.ToInt32(Console.ReadLine());
                switch (Input)
                {
                    case 1: BookRoom(); break;
                    case 2: CheckIn(); break;
                    case 3: CheckOut(); break;
                    case 4: ViewRooms(); break;
                    case 5: History(); break;
                    case 6: Exit(); break;

                }

            }
            static void BookRoom()//compare dates, date validation, storage of information
            {
               
                string RoomT = "";
                bool Valid = false;
                bool Booked = false;

                Console.WriteLine("Enter guest name: ");
                GuestName = Console.ReadLine();//Get name first

                while (Valid == false)
                {
                    Console.WriteLine("Enter Room Type (Single/Double/Suite): ");//Get the room type second.
                    RoomT = Console.ReadLine().ToUpper();
                    if (!(RoomT == RoomType[0] || RoomT == RoomType[1] || RoomT == RoomType[2]))
                    {
                        Console.WriteLine("Enter a valid room type!");
                    }
                    else
                    {
                        for (int i = 0; i < RoomType.Count; i++)
                        {
                            if (RoomT == RoomType[i])
                            {
                                RoomNum = Rooms[i];
                            }

                        }

                        Valid = true;
                    }
                }
                
                string input;
                Valid = false;
                
                while (Valid == false)
                {
                    Console.WriteLine("Enter START Date (YYYY/MM/DD):");
                    input = Console.ReadLine();

                   Valid = DateTime.TryParse(input, out targetDate);
                    if (Valid == false)
                    {
                        Console.WriteLine("Enter a correct calendar date!");
                    }
                }
                Valid= false;
                StartDate = targetDate;
                while (Valid == false)
                {
                    Console.WriteLine("Enter END Date (YYYY/MM/DD):");
                    input = Console.ReadLine();

                    Valid = DateTime.TryParse(input, out EndDate);
                    if (StartDate > EndDate)
                    {
                        Valid = false;
                        Console.WriteLine("The check in date is later than the check out date. Please enter a valid date.");
                        
                    }
                  
                    
                }

                
                



             
                    for (int i = 0; i < roomInfo.Count; i++)
                    {
                        if (targetDate >= roomDate[i] && targetDate <= roomDate[i+1] && RoomNum == roomNums[i] )
                        {
                            Console.WriteLine("The date range with the room type is already taken");
                         i = roomInfo.Count;
                        Booked = true;
                        }
                       
                    }
                    
                    if (Booked == false)
                    {
                         roomCode = "Room " + RoomNum + ", " + "Guest: " + GuestName + ", " + "From: " + StartDate + " to " + EndDate;
                        Console.WriteLine($"Room {RoomNum} has been booked for {GuestName} from {StartDate} to {EndDate}.");
                        roomInfo.Add(roomCode);
                    roomDate.Add(StartDate);
                    roomDate.Add(EndDate);
                    roomNums.Add(RoomNum);
                        GuestRoom.Add(GuestName);
                    takenRoomDate.Add(RoomNum+", "+StartDate+", "+EndDate);
                    }
                
            }


            static void CheckIn()
            {
                bool valid = false;
                Console.WriteLine("Enter guest name: ");
                GuestName = Console.ReadLine();
                Console.WriteLine("Enter room number: ");
                RoomNum = Convert.ToInt32(Console.ReadLine());
                for (int i = 0; i < GuestRoom.Count; i++)
                {
                    if (GuestName  == GuestRoom[i] && RoomNum == roomNums[i])
                    {
                        check = true;
                        i = GuestRoom.Count;
                        valid = true;
                    }

                }
                if (valid == true)
                    Console.WriteLine($"{GuestName} has been checked into room {RoomNum}");
                else
                    Console.WriteLine("Wrong Guest Name or Room Number has been inserted.");
            }
            static void CheckOut()
            {
                bool valid = false;
                Console.WriteLine("Enter guest name: ");
                GuestName = Console.ReadLine();
                Console.WriteLine("Enter room number: ");
                RoomNum = Convert.ToInt32(Console.ReadLine());
                for (int i = 0; i < GuestRoom.Count; i++)
                {
                    if ((GuestName  == GuestRoom[i]) && RoomNum==roomNums[i] && (check == true))
                    {
                        valid = true;
                        check = false;
                    }

                }
                if (valid == true)
                    Console.WriteLine($"{GuestName} has been checked out of room {RoomNum}");
                else
                    Console.WriteLine("Wrong Guest Name or Room Number has been inserted.");
            }
            static void ViewRooms()
            {
                string input = "";
                bool Valid = false;
                bool Booked = false;
                DateTime StartDate = default, EndDate = default, targetDate = default;
              

                while (Valid == false)
                {
                    Console.WriteLine("Enter check-in Date (YYYY/MM/DD):");
                    input = Console.ReadLine();

                    Valid = DateTime.TryParse(input, out targetDate);
                    if (Valid == false)
                    {
                        Console.WriteLine("Enter a correct calendar date!");
                    }
                }
                Valid = false;
                StartDate = targetDate;
                while (Valid == false)
                {
                    Console.WriteLine("Enter check-out Date (YYYY/MM/DD):");
                    input = Console.ReadLine();

                    Valid = DateTime.TryParse(input, out EndDate);
                   
                    if (StartDate > EndDate)
                    {
                        Valid = false;
                        Console.WriteLine("The check in date is later than the check out date. Please enter a valid date.");

                    }


                }






               
                for (int i = 0; i <takenRoomDate.Count; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        if (((Rooms[j] + ", " + StartDate + ", " + EndDate) != takenRoomDate[i]))
                            Console.WriteLine($"Room {Rooms[j]} ({RoomType[j]})");
                        
                    }
                    

                }
               
                
                   

                
            }










            static void History()
            {
                for (int i = 0; i < roomInfo.Count; i++)
                {
                    Console.WriteLine(roomInfo[i]);
                }
                if (roomInfo.Count == 0)
                {
                    Console.WriteLine("No history to display");
                }
            }
            static void Exit()
            {
                Input = 6;
            }
           
          
        }
        

    }

}



