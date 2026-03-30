using Avalonia.Controls;
using demka27.Models;
using MsBox.Avalonia;
using System.Linq;

namespace demka27;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Guest_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        RoomWindow productsWindw = new RoomWindow();
        productsWindw.Show();
        Close();
    }

    private async void Auth_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        using var context = new VahitovaContext();
        var login = LoginTextBox.Text;
        var password = PasswordTextBox.Text;

        var user = context.Users.FirstOrDefault(x => x.Email == login && x.Password == password);

        if (user != null)
        {
            if (user.RoleId == 1)
            {
                Class1.isAdmin = true;
            }

            RoomWindow productsWindw = new RoomWindow(user);
            productsWindw.Show();
            Close();
        }
        else
        {
            var message = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Некорректные данные", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            await message.ShowAsync();
        }
    }
}