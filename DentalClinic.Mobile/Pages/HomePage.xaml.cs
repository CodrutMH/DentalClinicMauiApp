using DentalClinic.Mobile.Data;
using DentalClinic.Mobile.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DentalClinic.Mobile.Pages;

public partial class HomePage : ContentPage
{
    private readonly ClinicDatabase _db;
    private readonly HomeVm _vm = new();

    public HomePage(ClinicDatabase db)
    {
        InitializeComponent();
        _db = db;
        BindingContext = _vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        var today = DateTime.Today;

        var appts = await _db.GetAppointmentsAsync();
        var patients = await _db.GetPatientsAsync();

        _vm.TotalPatients = patients.Count;

        _vm.TodayAppointments = appts.Count(a =>
            a.ScheduledAt.Date == today);

        _vm.PendingAppointments = appts.Count(a =>
            a.Status == "Scheduled");

        var next = appts
            .Where(a => a.ScheduledAt >= DateTime.Now &&
                        a.Status == "Scheduled")
            .OrderBy(a => a.ScheduledAt)
            .FirstOrDefault();

        _vm.NextAppointmentText = next == null
            ? "No upcoming appointments."
            : $"{next.ScheduledAt:yyyy-MM-dd HH:mm}";

        _vm.WelcomeText = "Welcome, admin (Admin)";
    }

    private async void Users_Clicked(object sender, EventArgs e) => await Shell.Current.GoToAsync(nameof(UsersPage));
    private async void Doctors_Clicked(object sender, EventArgs e) => await Shell.Current.GoToAsync(nameof(DoctorsPage));
    private async void Patients_Clicked(object sender, EventArgs e) => await Shell.Current.GoToAsync(nameof(PatientsPage));
    private async void Appointments_Clicked(object sender, EventArgs e) => await Shell.Current.GoToAsync(nameof(AppointmentsPage));
    private async void Reviews_Clicked(object sender, EventArgs e) => await Shell.Current.GoToAsync(nameof(ReviewsPage));

    private async void Logout_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.DisplayAlert("Logout", "Logged out.", "OK");
        await Shell.Current.GoToAsync("..");
    }
}

public class HomeVm : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    int _todayAppointments;
    int _pendingAppointments;
    int _totalPatients;
    string _welcomeText = "Welcome!";
    string _nextAppointmentText = "Loading...";

    public int TodayAppointments { get => _todayAppointments; set { _todayAppointments = value; OnChanged(); } }
    public int PendingAppointments { get => _pendingAppointments; set { _pendingAppointments = value; OnChanged(); } }
    public int TotalPatients { get => _totalPatients; set { _totalPatients = value; OnChanged(); } }

    public string WelcomeText { get => _welcomeText; set { _welcomeText = value; OnChanged(); } }
    public string NextAppointmentText { get => _nextAppointmentText; set { _nextAppointmentText = value; OnChanged(); } }

    void OnChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}