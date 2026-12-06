using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using RepoStudyPP.Data;
using RepoStudyPP.Models;

namespace RepoStudyPP;

public partial class MainWindow
{
    private void RequestTypeBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (RequestsPage.RequestsPage.AdoptionRequestFields is null || RequestsPage.RequestsPage.SurrenderRequestFields is null)
            return;

        bool adoption = (RequestsPage.RequestsPage.RequestTypeBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() == "Adoption";
        RequestsPage.RequestsPage.AdoptionRequestFields.Visibility = adoption ? Visibility.Visible : Visibility.Collapsed;
        RequestsPage.RequestsPage.SurrenderRequestFields.Visibility = adoption ? Visibility.Collapsed : Visibility.Visible;
    }

    private void UpdateRequestFormAccess()
    {
        bool canCreate = _currentUser is null || IsClient;
        RequestsPage.RequestsPage.RequestFormCard.Visibility = canCreate ? Visibility.Visible : Visibility.Collapsed;
        RequestsPage.RequestsPage.RequestJournalCard.Visibility = _currentUser is null
            ? Visibility.Collapsed : Visibility.Visible;

        RequestsPage.RequestsPage.RequestClientNameBox.Text = _currentUser?.FullName ?? "";
        RequestsPage.RequestsPage.RequestClientPhoneBox.Text = _currentUser?.Phone ?? "";
        RequestsPage.RequestsPage.RequestClientNameBox.IsReadOnly = _currentUser is not null;
        RequestsPage.RequestsPage.RequestClientPhoneBox.IsReadOnly = _currentUser is not null;

        RequestsPage.RequestsPage.RequestAnimalBox.ItemsSource = AnimalStore.Animals
            .Where(a => a.Status != "На лечении")
            .ToList();
        RequestsPage.RequestsPage.RequestAnimalBox.SelectedItem = null;
    }

    private void RefreshRequestList()
    {
        if (RequestsPage.RequestsPage.RequestsList is null)
            return;

        IEnumerable<RequestItem> requests = RequestStore.Requests;

        if (IsClient && _currentUser is not null)
        {
            requests = requests.Where(r =>
                r.ClientName.Equals(_currentUser.FullName, StringComparison.OrdinalIgnoreCase) ||
                r.Phone.Equals(_currentUser.Phone, StringComparison.OrdinalIgnoreCase));
        }

        var list = requests.OrderByDescending(r => r.Date)
                           .ThenByDescending(r => r.Id)
                           .ToList();

        RequestsPage.RequestsPage.RequestsList.ItemsSource = list;
        RequestsPage.RequestsPage.RequestsCountLabel.Text = $"Всего заявок: {list.Count}";
        _selectedRequest = null;
        RequestsPage.RequestsPage.ProcessRequestButton.Visibility = Visibility.Collapsed;
    }

    private void CreateRequestButton_Click(object sender, RoutedEventArgs e)
    {
        RequestsPage.RequestsPage.RequestErrorText.Text = "";

        if (_currentUser is not null && !IsClient)
        {
            RequestsPage.RequestsPage.RequestErrorText.Text = "Заявки может оформлять клиент.";
            return;
        }

        string clientName = _currentUser?.FullName ?? RequestsPage.RequestsPage.RequestClientNameBox.Text.Trim();
        string clientPhone = _currentUser?.Phone ?? RequestsPage.RequestsPage.RequestClientPhoneBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(clientName) || string.IsNullOrWhiteSpace(clientPhone))
        {
            RequestsPage.RequestsPage.RequestErrorText.Text = "Укажите ФИО и номер телефона.";
            return;
        }

        bool adoption = (RequestsPage.RequestsPage.RequestTypeBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() == "Adoption";
        string animalNumber = "";
        string animalName = "";
        string description = "";

        if (adoption)
        {
            if (RequestsPage.RequestsPage.RequestAnimalBox.SelectedItem is not AnimalItem animal)
            {
                RequestsPage.RequestsPage.RequestErrorText.Text = "Выберите животное.";
                return;
            }

            animalNumber = animal.Number;
            animalName = animal.Name;
        }
        else
        {
            description = RequestsPage.RequestsPage.SurrenderDescriptionBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(description))
            {
                RequestsPage.RequestsPage.RequestErrorText.Text = "Опишите животное, которое хотите передать в приют.";
                return;
            }
        }

        if (!DateTime.TryParseExact(RequestsPage.RequestsPage.RequestDateBox.Text.Trim(), "dd.MM.yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            RequestsPage.RequestsPage.RequestErrorText.Text = "Введите дату в формате ДД.ММ.ГГГГ.";
            return;
        }

        int id = RequestStore.Requests.Count == 0
            ? 1 : RequestStore.Requests.Max(r => r.Id) + 1;

        RequestStore.Requests.Add(new RequestItem
        {
            Id = id,
            ClientName = clientName,
            Phone = clientPhone,
            TypeValue = adoption ? RequestType.Adoption : RequestType.Surrender,
            AnimalNumber = animalNumber,
            AnimalName = animalName,
            AnimalDescription = description,
            Date = date
        });

        RequestsPage.RequestsPage.SurrenderDescriptionBox.Text = "";
        RequestsPage.RequestsPage.RequestAnimalBox.SelectedItem = null;
        RefreshRequestList();
        GlobalMessageText.Text = $"Заявка №{id} оформлена.";
    }

    private void RequestsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selectedRequest = RequestsPage.RequestsPage.RequestsList.SelectedItem as RequestItem;

        bool canProcess = _selectedRequest is not null
            && (IsAdmin || IsVolunteer)
            && _selectedRequest.TypeValue == RequestType.Adoption
            && _selectedRequest.Status == "Новая";

        RequestsPage.RequestsPage.ProcessRequestButton.Visibility = canProcess
            ? Visibility.Visible : Visibility.Collapsed;
    }

    private void ProcessRequestButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedRequest is null || (!IsAdmin && !IsVolunteer))
            return;

        var animal = AnimalStore.Animals.FirstOrDefault(a =>
            a.Number.Equals(_selectedRequest.AnimalNumber, StringComparison.OrdinalIgnoreCase));

        if (animal is null)
        {
            GlobalMessageText.Text = "Животное из заявки не найдено.";
            return;
        }

        if (animal.Status == "На лечении")
        {
            GlobalMessageText.Text = "Нельзя оформить выдачу животного на лечении.";
            return;
        }

        AnimalStore.Animals.Remove(animal);
        AnimalStore.AdoptedCount++;
        _selectedRequest.Status = "Выдано в семью";

        RefreshRequestList();
        UpdateStatistics();
        RefreshAnimalList();
        GlobalMessageText.Text = $"Животное «{animal.Name}» выдано в семью.";
    }
}
