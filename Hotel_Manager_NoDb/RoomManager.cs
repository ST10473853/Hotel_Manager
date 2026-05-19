using System.Collections.Generic;

namespace Hotel_Manager_NoDb
{
    /* RoomManager is responsible for managing the list of rooms
     * The Window's job is to handle button clicks and show messages
     * This class' job is to add, update, delete rooms
     * Same idea as RentBudget handling the calculation logic 
     * while the Window just calls the method and shows the result
     */
    public class RoomManager
    {
        // The list of rooms - only this class should change it directly
        private List<Room> rooms = new List<Room>();

        // CREATE - adds a new room to the list
        public bool AddRoom(Room room)
        {
            // Check if a room with this number already exists
            foreach (Room existingRoom in rooms)
            {
                if (existingRoom.RoomNumber == room.RoomNumber)
                {
                    return false; // signals to the Window that the add failed
                }
            }
            rooms.Add(room);
            return true; // signals to the Window that the add worked
        }

        // READ - returns the full list so the Window can bind it to the ListView
        public List<Room> GetAllRooms()
        {
            return rooms;
        }

        // UPDATE - finds the room by room number and updates its type and status
        // Returns false if no room with that number is found
        public bool UpdateRoom(Room updatedRoom)
        {
            //Looks at each Room object existing in the list 
            foreach (Room room in rooms)
            {
                //Finds the room in the list that matches the selected room number
                if (room.RoomNumber == updatedRoom.RoomNumber)
                {
                    room.RoomType = updatedRoom.RoomType; 
                    room.Status = updatedRoom.Status;
                    return true;
                }
            }
            return false;
        }

        // DELETE - removes a room by room number
        // Returns false if no room with that number is found
        public bool DeleteRoom(int roomNumber)
        {
            foreach (Room room in rooms)
            {
                if (room.RoomNumber == roomNumber)
                {
                    rooms.Remove(room);
                    return true;
                }
            }
            return false;
        }
    }
}
