using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using RepoStudyPP.Data;
using RepoStudyPP.Models;

namespace RepoStudyPP;

public partial class MainWindow
{
    private void UpdateReport()
    {
        ReportsPage.ReportAnimalsText.Text = $"Животных в приюте: {AnimalStore.Animals.Count}";
        ReportsPage.ReportAdoptedText.Text = $"Отданы в семьи: {AnimalStore.AdoptedCount}";
        ReportsPage.ReportTreatmentText.Text = $"На лечении: {AnimalStore.Animals.Count(a => a.Status == "На лечении")}";
        ReportsPage.ReportWaitingText.Text = $"Ожидают семью: {AnimalStore.Animals.Count(a => a.Status == "Ожидает семью")}";
        ReportsPage.ReportRequestsText.Text = $"Всего заявок: {RequestStore.Requests.Count}";
        ReportsPage.ReportVetText.Text = $"Ветеринарных записей: {VeterinaryStore.Records.Count}";
    }
}
