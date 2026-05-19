using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hotel_Manager_NoDb
{

    //Ths class is the only place in the project that talks to the MySQL Workbench
    // Windows job is to handle button clicks
    //This classes job is to create, read and update from and to the database


    public class RoomDatabase
    {

        private string connectionString =
    "server=localhost;database=Hotel__Manager;uid=root;pwd=Abdullah786wazar!;SslMode=Disabled;";

        //Create - Insert the room in the DB

        public void AddRoom (Room room)
        {
            
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {

                connection.Open ();

                //Placeholders for the real values to prevent SQL injection
                string query = "INSERT INTO Room (RoomNumber, RoomType, RoomStatus) VALUES (@RoomNumber, @RoomType, @RoomStatus)";
                     
                MySqlCommand command = new MySqlCommand(query, connection);

                //Parameterised queries to prevent SQL injection - Safest way to write to the DB 
                //The useres input is seperate from the sql command
                command.Parameters.AddWithValue("@RoomNumber", room.RoomNumber);
                command.Parameters.AddWithValue("@RoomType", room.RoomType);
                command.Parameters.AddWithValue("@RoomStatus", room.Status);

                //When you do not expect rows back from the DB
                command.ExecuteNonQuery(); //Insert, Delete and Update commands use ExecuteNonQuery

            }
        }

        //Read Method

        public List<Room> ReadAllRooms()
        {
            List<Room> rooms = new List<Room>();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT RoomNumber, RoomType, RoomStatus FROM Room";
                MySqlCommand command = new MySqlCommand(query, connection);

                //Execute reader is for select queries - gives us a reader to walk through the rows in the DB
                MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    //Read() returns true if there is another row to read, false if we have reached the end of the result set
                    Room room = new Room
                    {
                        RoomNumber = reader.GetInt32("RoomNumber"),
                        RoomType = reader.GetString("RoomType"),
                        Status = reader.GetString("RoomStatus")
                    };
                    rooms.Add(room);
                }
                return rooms;
            }
        }

        public void UpdateRoom(Room room)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string query = "UPDATE Room SET RoomType = @RoomType, RoomStatus = @RoomStatus WHERE RoomNumber = @RoomNumber";

                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@RoomNumber", room.RoomNumber);
                command.Parameters.AddWithValue("@RoomType", room.RoomType);
                command.Parameters.AddWithValue("@RoomStatus", room.Status);

                command.ExecuteNonQuery();
            }
        }

        public void DeleteRoom(int roomNumber)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string query = "DELETE FROM Room WHERE RoomNumber = @RoomNumber";

                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@RoomNumber", roomNumber);

                command.ExecuteNonQuery();
            }
        }

    }
}
