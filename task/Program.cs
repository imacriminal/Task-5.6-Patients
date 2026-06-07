using System;
using System.Collections.Generic;

namespace Hospital
{
    class Patient
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int RoomId { get; set; }
        public int DoctorId { get; set; }
    }

    class Room
    {
        public int Id { get; set; }
        public string Number { get; set; }
    }

    class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    class PatState
    {
        public int PatientId { get; set; }
        public string State { get; set; }
    }

    class Program
    {
        static List<Patient> patients = new List<Patient>();
        static List<Room> rooms = new List<Room>();
        static List<Doctor> doctors = new List<Doctor>();
        static List<PatState> states = new List<PatState>();

        static int patientId = 1;
        static int roomId = 1;
        static int doctorId = 1;

        static void Main()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ЖУРНАЛ БОЛЬНЫХ ===\n");

                Console.WriteLine("1. Добавить больного");
                Console.WriteLine("2. Добавить палату");
                Console.WriteLine("3. Добавить врача");
                Console.WriteLine("4. Добавить состояние больного");
                Console.WriteLine("5. Показать состояние больного");
                Console.WriteLine("6. Кол-во больных в палате");
                Console.WriteLine("7. Кол-во больных у врача");
                Console.WriteLine("0. Выход");

                Console.Write("\nВыбор: ");
                string choice = Console.ReadLine();

                if (choice == "1") AddPatient();
                else if (choice == "2") AddRoom();
                else if (choice == "3") AddDoctor();
                else if (choice == "4") AddState();
                else if (choice == "5") ShowState();
                else if (choice == "6") CountInRoom();
                else if (choice == "7") CountByDoctor();
                else if (choice == "0") break;

                Console.WriteLine("\nEnter...");
                Console.ReadLine();
            }
        }

        static void AddPatient()
        {
            Console.Write("Имя больного: ");
            string name = Console.ReadLine();

            Console.Write("ID палаты: ");
            int rid = int.Parse(Console.ReadLine());

            Console.Write("ID врача: ");
            int did = int.Parse(Console.ReadLine());

            patients.Add(new Patient
            {
                Id = patientId++,
                Name = name,
                RoomId = rid,
                DoctorId = did
            });

            Console.WriteLine("Больной добавлен!");
        }

        static void AddRoom()
        {
            Console.Write("Номер палаты: ");
            string num = Console.ReadLine();

            rooms.Add(new Room
            {
                Id = roomId++,
                Number = num
            });

            Console.WriteLine("Палата добавлена!");
        }

        static void AddDoctor()
        {
            Console.Write("Имя врача: ");
            string name = Console.ReadLine();

            doctors.Add(new Doctor
            {
                Id = doctorId++,
                Name = name
            });

            Console.WriteLine("Врач добавлен!");
        }

        static void AddState()
        {
            Console.Write("ID больного: ");
            int pid = int.Parse(Console.ReadLine());

            Console.Write("Состояние: ");
            string state = Console.ReadLine();

            states.Add(new PatState
            {
                PatientId = pid,
                State = state
            });

            Console.WriteLine("Состояние добавлено!");
        }

        static void ShowState()
        {
            Console.Write("ID больного: ");
            int pid = int.Parse(Console.ReadLine());

            var st = states.Find(s => s.PatientId == pid);

            if (st != null)
                Console.WriteLine("Состояние: " + st.State);
            else
                Console.WriteLine("Данных нет!");
        }

        static void CountInRoom()
        {
            Console.Write("ID палаты: ");
            int rid = int.Parse(Console.ReadLine());

            int count = 0;

            foreach (var p in patients)
            {
                if (p.RoomId == rid)
                    count++;
            }

            Console.WriteLine("Больных в палате: " + count);
        }

        static void CountByDoctor()
        {
            Console.Write("ID врача: ");
            int did = int.Parse(Console.ReadLine());

            int count = 0;

            foreach (var p in patients)
            {
                if (p.DoctorId == did)
                    count++;
            }

            Console.WriteLine("Больных у врача: " + count);
        }
    }
}