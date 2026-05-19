using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace Hotel_Manager_NoDb
{
    public partial class MainWindow : Window
    {
        // The manager handles the list - the Window just calls its methods
        private RoomManager manager = new RoomManager();
        private RoomDatabase database = new RoomDatabase();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                RefreshList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection failed:\n\n" + ex.Message);
            }
        }
        // Helper method - rebinds the ListView whenever something changes
        private void RefreshList()
        {
            lvRooms.ItemsSource = null;
            lvRooms.ItemsSource = database.ReadAllRooms();
        }

        // CREATE - This method will use the add method from Room Manager
        private void btn_Add_Click(object sender, RoutedEventArgs e)
        {
            //1. Get the user input
            int roomNumber = int.Parse(txt_RoomNumber.Text);
            string roomType = txt_RoomType.Text.Trim();
            string status = txt_Status.Text.Trim();

            //2. Now you can make actual Room Object
            Room newRoom = new Room
            {
                RoomNumber = roomNumber,
                RoomType = roomType,
                Status = status
            };


            //3. pass the actual object with values to the AddRoom method and store the bool value it returns
            bool added = manager.AddRoom(newRoom);

            try
            {
                database.AddRoom(newRoom);
                RefreshList();
                MessageBox.Show($"Room {roomNumber} added to database successfully.");
            }
            catch (Exception ex)
            {
                //Most likely error: trying to add a room number that already exists
                // because RoomNumber is the primary key in the database and must be unique
                MessageBox.Show("Could not add the room. \n\n" + ex.Message);
            }

        }

        // SELECTION CHANGED - fill input fields from the selected row
        private void lvRooms_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //Store the current selected list view item as a Room object
            Room selected = lvRooms.SelectedItem as Room;

            if (selected != null)
            {
                //populate the textboxes with the current selected Room object details
                txt_RoomNumber.Text = selected.RoomNumber.ToString();
                txt_RoomType.Text = selected.RoomType;
                txt_Status.Text = selected.Status;
            }
        }

        // UPDATE
        private void btn_Update_Click(object sender, RoutedEventArgs e)
        {
            Room selected = lvRooms.SelectedItem as Room;

            if (selected == null)
            {
                MessageBox.Show("Please select a room from the list to update.");
                return;
            }

            Room updatedRoom = new Room
            {
                RoomNumber = selected.RoomNumber,
                RoomType = txt_RoomType.Text.Trim(),
                Status = txt_Status.Text.Trim()
            };

            try
            {
                database.UpdateRoom(updatedRoom);
                RefreshList();
                MessageBox.Show($"Room {selected.RoomNumber} updated successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update the room.\n\n" + ex.Message);
            }
        }

        // DELETE
        private void btn_Delete_Click(object sender, RoutedEventArgs e)
        {
            Room selected = lvRooms.SelectedItem as Room;

            if (selected == null)
            {
                MessageBox.Show("Please select a room from the list to delete.");
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"Are you sure you want to delete Room {selected.RoomNumber}?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    database.DeleteRoom(selected.RoomNumber);
                    RefreshList();
                    MessageBox.Show($"Room {selected.RoomNumber} deleted successfully.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not delete the room.\n\n" + ex.Message);
                }
            }
        }
        // REFRESH
        private void btn_Refresh_Click(object sender, RoutedEventArgs e)
        {
            RefreshList();
        }

       

    }
}
