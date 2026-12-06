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
            LoginPage.LoginPage.LoginBox.Text = "";
            LoginPage.LoginPage.PasswordBox.Password = "";
            LoginPage.LoginPage.LoginErrorText.Text = "";
            ShowPage(LoginPage);
            return;
        }

        _currentUser = null;
        ApplyRoleAccess();
        ShowPage(HomePage);
    }

    private void RegisterNav_Click(object sender, RoutedEventArgs e)
    {
        RegisterPage.RegisterPage.RegisterNameBox.Text = "";
        RegisterPage.RegisterPage.RegisterPhoneBox.Text = "";
        RegisterPage.RegisterPage.RegisterLoginBox.Text = "";
        RegisterPage.RegisterPage.RegisterPasswordBox.Password = "";
        RegisterPage.RegisterPage.RegisterErrorText.Text = "";
        RegisterPage.RegisterPage.RegisterRoleBox.SelectedIndex = 0;
        ShowPage(RegisterPage);
    }

    private void LoginNav_Click(object sender, RoutedEventArgs e) =>
        ShowPage(LoginPage);

    private void RegisterButton_Click(object sender, RoutedEventArgs e)
    {
        RegisterPage.RegisterPage.RegisterErrorText.Text = "";
        string name = RegisterPage.RegisterPage.RegisterNameBox.Text.Trim();
        string phone = RegisterPage.RegisterPage.RegisterPhoneBox.Text.Trim();
        string login = RegisterPage.RegisterPage.RegisterLoginBox.Text.Trim();
        string password = RegisterPage.RegisterPage.RegisterPasswordBox.Password;
        string roleText = (RegisterPage.RegisterPage.RegisterRoleBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "Client";

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone)
            || string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            RegisterPage.RegisterPage.RegisterErrorText.Text = "Заполните все поля.";
            return;
        }

        if (UserStore.Users.Any(u => u.Login.Equals(login, StringComparison.OrdinalIgnoreCase)))
        {
            RegisterPage.RegisterPage.RegisterErrorText.Text = "Такой логин уже занят.";
            return;
        }

        if (!Enum.TryParse(roleText, out UserRole role))
        {
            RegisterPage.RegisterPage.RegisterErrorText.Text = "Выберите роль.";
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
        string login = LoginPage.LoginPage.LoginBox.Text.Trim();
        string password = LoginPage.LoginPage.PasswordBox.Password;

        var user = UserStore.Users.FirstOrDefault(item =>
            item.Login.Equals(login, StringComparison.OrdinalIgnoreCase) &&
            item.Password == password);

        if (user is null)
        {
            LoginPage.LoginPage.LoginErrorText.Text = "Неверный логин или пароль.";
            return;
        }

        _currentUser = user;
        LoginPage.LoginPage.LoginErrorText.Text = "";
        ApplyRoleAccess();
        ShowPage(ShelterPage);
        UpdateStatistics();
        RefreshAnimalList();
    }
}
