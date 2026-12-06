using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using RepoStudyPP.Models;
using RepoStudyPP.Data;

namespace RepoStudyPP;

public partial class MainWindow : Window
{
    private User? _currentUser;
    private RequestItem? _selectedRequest;

    public MainWindow()
    {
        InitializeComponent();
        AttachPageEvents();

        RequestsPage.RequestDateBox.Text = DateTime.Today.ToString("dd.MM.yyyy");
        VeterinaryPage.VetDateBox.Text = DateTime.Today.ToString("dd.MM.yyyy");
        AddAnimalPage.NewAnimalDateBox.Text = DateTime.Today.ToString("dd.MM.yyyy");

        ShelterPage.SpeciesFilterBox.ItemsSource = new[] { "Все виды", "Собака", "Кошка", "Другое" };
        ShelterPage.SpeciesFilterBox.SelectedIndex = 0;
        ShelterPage.GenderFilterBox.ItemsSource = new[] { "Любой пол", "Самка", "Самец" };
        ShelterPage.GenderFilterBox.SelectedIndex = 0;
        UpdateBreedFilter();

        RefreshAnimalList();
        RefreshRequestList();
        RefreshVeterinaryList();
        ApplyRoleAccess();
        ShowPage(HomePage);
    }

    private bool IsAdmin => _currentUser?.Role == UserRole.Admin;
    private bool IsVolunteer => _currentUser?.Role == UserRole.Volunteer;
    private bool IsClient => _currentUser?.Role == UserRole.Client;
    private bool IsVeterinarian => _currentUser?.Role == UserRole.Veterinarian;

    private void ShowPage(FrameworkElement page)
    {
        HomePage.Visibility = Visibility.Collapsed;
        ShelterPage.Visibility = Visibility.Collapsed;
        LoginPage.Visibility = Visibility.Collapsed;
        RegisterPage.Visibility = Visibility.Collapsed;
        AddAnimalPage.Visibility = Visibility.Collapsed;
        RequestsPage.Visibility = Visibility.Collapsed;
        VeterinaryPage.Visibility = Visibility.Collapsed;
        ReportsPage.Visibility = Visibility.Collapsed;

        page.Visibility = Visibility.Visible;
        GlobalMessageText.Text = "";
    }

    private void ApplyRoleAccess()
    {
        CurrentUserText.Text = _currentUser is null
            ? "Гость"
            : $"{_currentUser.FullName} — {GetRoleName(_currentUser.Role)}";

        AccountButton.Content = _currentUser is null ? "Войти" : "Выйти";
        RequestsNavButton.Visibility = Visibility.Visible;
        VeterinaryNavButton.Visibility = IsVeterinarian
            ? Visibility.Visible : Visibility.Collapsed;
        ReportsNavButton.Visibility = IsAdmin
            ? Visibility.Visible : Visibility.Collapsed;
        AddAnimalNavButton.Visibility = IsAdmin || IsVolunteer
            ? Visibility.Visible : Visibility.Collapsed;

        RequestsNavButton.IsEnabled = true;
        RefreshRequestList();
    }

    private static string GetRoleName(UserRole role) => role switch
    {
        UserRole.Admin => "Администратор",
        UserRole.Client => "Клиент",
        UserRole.Volunteer => "Волонтёр",
        UserRole.Veterinarian => "Ветеринар",
        _ => "Гость"
    };

 
    private void AttachPageEvents()
    {
        HomePage.OpenShelterButton.Click += ShelterNav_Click;
        HomePage.OpenAccountButton.Click += AccountButton_Click;
        LoginPage.LoginSubmitButton.Click += LoginButton_Click;
        LoginPage.GoToRegisterButton.Click += RegisterNav_Click;
        RegisterPage.RegisterSubmitButton.Click += RegisterButton_Click;
        RegisterPage.BackToLoginButton.Click += LoginNav_Click;
        ShelterPage.AnimalSearchBox.TextChanged += AnimalSearchBox_TextChanged;
        ShelterPage.SpeciesFilterBox.SelectionChanged += AnimalFilter_SelectionChanged;
        ShelterPage.GenderFilterBox.SelectionChanged += AnimalFilter_SelectionChanged;
        ShelterPage.BreedFilterBox.SelectionChanged += AnimalFilter_SelectionChanged;
        ShelterPage.AnimalsList.SelectionChanged += AnimalsList_SelectionChanged;
        AddAnimalPage.SaveAnimalButton.Click += SaveAnimalButton_Click;
        AddAnimalPage.CancelAddAnimalButton.Click += ShelterNav_Click;
        RequestsPage.RequestTypeBox.SelectionChanged += RequestTypeBox_SelectionChanged;
        RequestsPage.CreateRequestButton.Click += CreateRequestButton_Click;
        RequestsPage.RequestsList.SelectionChanged += RequestsList_SelectionChanged;
        RequestsPage.ProcessRequestButton.Click += ProcessRequestButton_Click;
        VeterinaryPage.SaveVetButton.Click += SaveVetButton_Click;
    }

}
