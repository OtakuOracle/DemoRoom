using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using demka27.Models;
using MsBox.Avalonia;
using System;
using System.IO;
using System.Linq;

namespace demka27;

public partial class AddEditRoom : Window
{
    User localUser;
    private Room _room;
    private string ImageName;
    private string _currentPhotoPath;


    public AddEditRoom()
    {
        InitializeComponent();
        LoadTypeRoom();

        DataContext = new Room();
    }


    public AddEditRoom(User user)
    {
        localUser = user;
    }

    public AddEditRoom(User user, Room room)
    {
        InitializeComponent();
        using var context = new VahitovaContext();
        _room = room;
        localUser = user;
        LoadTypeRoom();
        DataContext = _room;
        EditBut.IsVisible = true;
        DeleteBut.IsVisible = true;
        ImageBox.Source = _room.GetPhoto;
        var a = _room.TypeRoomId;

        TypeRoom.SelectedItem = context.TypeRooms.Where(x => x.TypeRoomId == a).Select(x => x.TypeRoomName).FirstOrDefault();
       
    }

    private void Back_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var roomWindow = new RoomWindow(localUser);
        roomWindow.Show();
        this.Close();
    }


    private bool ValidateProduct(Room r)
    {
        if (r.Cost.HasValue && r.Cost < 0)
        {
            var errorPrice = MessageBoxManager.GetMessageBoxStandard(
                "Ошибка",
                "Цена не должна быть отрицательной",
                MsBox.Avalonia.Enums.ButtonEnum.Ok,
                MsBox.Avalonia.Enums.Icon.Error);
            errorPrice.ShowAsync();
            return false;
        }

        return true;
    }


    private async void Add_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        try
        {
            using var context = new VahitovaContext();
            var newRoom = DataContext as Room;

            if (!ValidateProduct(newRoom))
            {
                return;
            }

            if (TypeRoom.SelectedItem != null)
            {
                var type = TypeRoom.SelectedItem.ToString();
               

                var typeFin = context.TypeRooms.Where(x => x.TypeRoomName == type).Select(x => x.TypeRoomId).FirstOrDefault();
               

                newRoom.TypeRoomId = typeFin;

                newRoom.Photo = "images/" + ImageName;
               

                context.Rooms.Add(newRoom);
                await context.SaveChangesAsync();

                var message = MessageBoxManager.GetMessageBoxStandard("Успех", "Комната создана", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
                await message.ShowAsync();

                var roomWindow = new RoomWindow();
                roomWindow.Show();
                this.Close();
            }
            else
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Пожалуйста, заполните все поля", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
            }
        }
        catch (Exception ex)
        {
            var excep = ex.ToString();
            var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", excep, MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            error.ShowAsync();
        }
    }

    private void LoadTypeRoom()
    {
        using var context = new VahitovaContext();
        var type = context.TypeRooms.Select(x => x.TypeRoomName).ToList();
        TypeRoom.ItemsSource = type;
    }
   



    private async void AddImage_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);

        var file = await topLevel.StorageProvider.SaveFilePickerAsync(new Avalonia.Platform.Storage.FilePickerSaveOptions
        {
            Title = "Добавить изображение",
            FileTypeChoices = new[]
            {
                FilePickerFileTypes.All
            }
        });

        if (file != null)
        {
            ImageBox.Source = new Bitmap(file.Path.LocalPath);
            ImageName = Guid.NewGuid().ToString() + ".png";
            var targetPath = AppDomain.CurrentDomain.BaseDirectory + "/images/" + ImageName;
            File.Copy(file.Path.LocalPath, targetPath);

        }
    }


    private async void Delete_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        using var context = new VahitovaContext();

        var roomId = _room.RoomId;

        var roomToDelete = context.Rooms.Where(x => x.RoomId == roomId).FirstOrDefault();

        if (roomToDelete != null)
        {
            context.Remove(roomToDelete);
            context.SaveChanges();
        }

        var nice = MessageBoxManager.GetMessageBoxStandard("Успех", "Комната удалена", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
        await nice.ShowAsync();

        var catalog = new RoomWindow();
        catalog.Show();
        this.Close();
    }

    private async void Edit_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        using var context = new VahitovaContext();

        try
        {
            var type = TypeRoom.SelectedItem.ToString();
           

            var typeFin = context.TypeRooms.Where(x => x.TypeRoomName == type).Select(x => x.TypeRoomId).FirstOrDefault();
           

            _room.TypeRoomId = typeFin;


            if (!string.IsNullOrEmpty(ImageName))
            {
                _room.Photo = "images/" + ImageName; 
            }
            else if (!string.IsNullOrEmpty(_currentPhotoPath))
            {
                _room.Photo = _currentPhotoPath;
            }


            if (!ValidateProduct(_room))
            {
                return;
            }

            context.Rooms.Update(_room);
            await context.SaveChangesAsync();

            var message = MessageBoxManager.GetMessageBoxStandard("Успех", "Комната изменена", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
            await message.ShowAsync();

            var catalog = new RoomWindow();
            catalog.Show();
            this.Close();

        }
        catch (Exception ex)
        {
            var exec = ex.ToString();
            var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", exec, MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            error.ShowAsync();
        }

    }
}