using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using RepoStudyPP.Data;
using RepoStudyPP.Models;

namespace RepoStudyPP;

public partial class MainWindow
{
    private void AccountButton_Click(object sender, RoutedEventArgs e)
    {
        if (_currentUser is null)
        {
            LoginPage.LoginBox.Text = "";
            LoginPage.PasswordBox.Password = "";
            LoginPage.LoginErrorText.Text = "";
            ShowPage(LoginPage);
            return;
        }

        _currentUser = null;
        ApplyRoleAccess();
        ShowPage(HomePage);
    }

    private void RegisterNav_Click(object sender, RoutedEventArgs e)
    {
        RegisterPage.RegisterNameBox.Text = "";
        RegisterPage.RegisterPhoneBox.Text = "";
        RegisterPage.RegisterLoginBox.Text = "";
        RegisterPage.RegisterPasswordBox.Password = "";
        RegisterPage.RegisterErrorText.Text = "";
        RegisterPage.RegisterRoleBox.SelectedIndex = 0;
        ShowPage(RegisterPage);
    }

    private void LoginNav_Click(object sender, RoutedEventArgs e) =>
        ShowPage(LoginPage);

    private void RegisterButton_Click(object sender, RoutedEventArgs e)
    {
        RegisterPage.RegisterErrorText.Text = "";
        string name = RegisterPage.RegisterNameBox.Text.Trim();
        string phone = RegisterPage.RegisterPhoneBox.Text.Trim();
        string login = RegisterPage.RegisterLoginBox.Text.Trim();
        string password = RegisterPage.RegisterPasswordBox.Password;
        string roleText = (RegisterPage.RegisterRoleBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "Client";

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone)
            || string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            RegisterPage.RegisterErrorText.Text = "Заполните все поля.";
            return;
        }

        if (UserStore.Users.Any(u => u.Login.Equals(login, StringComparison.OrdinalIgnoreCase)))
        {
            RegisterPage.RegisterErrorText.Text = "Такой логин уже занят.";
            return;
        }

        if (!Enum.TryParse(roleText, out UserRole role))
        {
            RegisterPage.RegisterErrorText.Text = "Выберите роль.";
            return;
        }

        var user = new User
        {
            FullName = name,
            Phone = phone,
            Login = login,
            Password = password,
            Role = role
        };

        UserStore.Users.Add(user);
        _currentUser = user;
        ApplyRoleAccess();
        ShowPage(ShelterPage);
        UpdateStatistics();
        RefreshAnimalList();
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        string login = LoginPage.LoginBox.Text.Trim();
        string password = LoginPage.PasswordBox.Password;

        var user = UserStore.Users.FirstOrDefault(item =>
            item.Login.Equals(login, StringComparison.OrdinalIgnoreCase) &&
            item.Password == password);

        if (user is null)
        {
            LoginPage.LoginErrorText.Text = "Неверный логин или пароль.";
            return;
        }

        _currentUser = user;
        LoginPage.LoginErrorText.Text = "";
        ApplyRoleAccess();
        ShowPage(ShelterPage);
        UpdateStatistics();
        RefreshAnimalList();
    }
}
