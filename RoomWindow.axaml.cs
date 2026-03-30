using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using demka27.Models;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using System.Linq;

namespace demka27;

public partial class RoomWindow : Window
{
    User localUser;

    public RoomWindow()
    {
        InitializeComponent();
        Visibility(3);
        Get();
        LoadBox();
        FioTextBlock.Text = "Гость";
        using var context = new VahitovaContext();

    }

    public RoomWindow(User user)
    {
        InitializeComponent();
        localUser = user;
        Visibility(user.RoleId);
        FioTextBlock.Text = user.FullName;
        using var context = new VahitovaContext();
        Get();
        LoadBox();
    }

    public void Visibility(int roleId)
    {
        switch (roleId)
        {
            case 1: SearchBox.IsVisible = true; Sort.IsVisible = true; Filter.IsVisible = true; AddButton.IsVisible = true; break;
            case 2: SearchBox.IsVisible = true; Sort.IsVisible = true; Filter.IsVisible = true; break;
        }
    }

    private void Get()
    {
        using var context = new VahitovaContext();

        var allRooms = context.Rooms
                                .Include(x => x.TypeRoom)
                                .ToList();
        switch (Sort.SelectedIndex)
        {
            case 0:
                allRooms = allRooms.OrderBy(x => x.Сapacity).ToList();
                break;
            case 1:
                allRooms = allRooms.OrderByDescending(x => x.Сapacity).ToList();
                break;
            case 2: 
                allRooms = allRooms.OrderBy(x => x.Cost).ToList();
                break;
            case 3: 
                allRooms = allRooms.OrderByDescending(x => x.Cost).ToList();
                break;
            default:
                allRooms = allRooms.OrderBy(x => x.Сapacity).ToList();
                break;
        }


        if (Filter.SelectedItem != null && Filter.SelectedItem.ToString() != "Все типы")
        {
            allRooms = allRooms.Where(x => x.TypeRoom.TypeRoomName == Filter.SelectedItem.ToString()).ToList();
        }


        if (SearchBox != null && !string.IsNullOrWhiteSpace(SearchBox.Text))
        {
            var searchTerm = SearchBox.Text.ToLower();
            allRooms = allRooms.Where(x =>
                (x.TypeRoom != null && !string.IsNullOrWhiteSpace(x.TypeRoom.TypeRoomName) && x.TypeRoom.TypeRoomName.ToLower().Contains(searchTerm)) ||
                (x.RoomName != null && !string.IsNullOrWhiteSpace(x.RoomName) && x.RoomName.ToLower().Contains(searchTerm))

            ).ToList();
        }

        RoomsBox.ItemsSource = allRooms;


    }



    private void SearchBox_KeyUp(object? sender, Avalonia.Input.KeyEventArgs e)
    {
        Get(); 
    }

    private void Sort_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        Get(); 
    }

    private void Filter_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        Get(); 

    }


    private void LoadBox() 
    {
        using var context = new VahitovaContext();

        var sup = context.TypeRooms.Select(x => x.TypeRoomName).ToList();

        sup.Add("Все типы");

        Filter.ItemsSource = sup.OrderByDescending(x => x == "Все типы");

        Filter.SelectedIndex = 0;


    }

    private void Back_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var main = new MainWindow();
        main.Show();
        this.Close();
    }

    private void AddButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {

        var add = new AddEditRoom(); 
        add.Show();
        this.Close(); 


    }

    private void RoomsBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (RoomsBox.SelectedItem is Room room)
        {
            if (localUser != null) 
            {
                var addedit = new AddEditRoom(localUser, room); 
                addedit.Show();
                this.Close(); 
            }
            else
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Пожалуйста, войдите в систему, чтобы редактировать", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                error.ShowAsync();
            }
        }
    }

}