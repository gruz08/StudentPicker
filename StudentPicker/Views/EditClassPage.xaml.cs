using StudentPicker.Models;
using StudentPicker.Services;

namespace StudentPicker.Views
{
    public partial class EditClassPage : ContentPage
    {
        private readonly FileService _fileService;
        private ClassGroup _classGroup;

        public EditClassPage(FileService fileService, string className)
        {
            InitializeComponent();
            _fileService = fileService;
            _classGroup = _fileService.LoadClass(className) ?? new ClassGroup(className);
            RefreshView();
        }

        private void RefreshView()
        {
            Title = $"Edycja klasy {_classGroup.ClassName}";
            PageTitleLabel.Text = $"Klasa: {_classGroup.ClassName}";
            ListCountLabel.Text = $"Uczniowie ({_classGroup.Students.Count}):";
            StudentsCollection.ItemsSource = null;
            StudentsCollection.ItemsSource = _classGroup.Students;
        }

        private async void OnAddStudentClicked(object sender, EventArgs e)
        {
            string firstName = FirstNameEntry.Text?.Trim() ?? string.Empty;
            string lastName = LastNameEntry.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
            {
                await DisplayAlert("B³¹d", "Podaj imiê i nazwisko ucznia.", "OK");
                return;
            }

            _classGroup.Students.Add(new Student(firstName, lastName));
            FirstNameEntry.Text = string.Empty;
            LastNameEntry.Text = string.Empty;
            RefreshView();
        }

        private async void OnEditStudentClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is Student student)
            {
                string newFirst = await DisplayPromptAsync(
                    "Edytuj imiê",
                    "Nowe imiê:",
                    initialValue: student.FirstName,
                    accept: "OK",
                    cancel: "Anuluj") ?? string.Empty;

                if (string.IsNullOrWhiteSpace(newFirst)) return;

                string newLast = await DisplayPromptAsync(
                    "Edytuj nazwisko",
                    "Nowe nazwisko:",
                    initialValue: student.LastName,
                    accept: "OK",
                    cancel: "Anuluj") ?? string.Empty;

                if (string.IsNullOrWhiteSpace(newLast)) return;

                student.FirstName = newFirst.Trim();
                student.LastName = newLast.Trim();
                RefreshView();
            }
        }

        private async void OnRemoveStudentClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is Student student)
            {
                bool confirmed = await DisplayAlert(
                    "Usuñ ucznia",
                    $"Czy na pewno chcesz usun¹æ ucznia '{student.FullName}'?",
                    "Usuñ", "Anuluj");

                if (!confirmed) return;

                _classGroup.Students.Remove(student);
                RefreshView();
            }
        }

        private async void OnRenameClassClicked(object sender, EventArgs e)
        {
            string newName = await DisplayPromptAsync(
                "Zmieñ nazwê klasy",
                "Nowa nazwa klasy:",
                initialValue: _classGroup.ClassName,
                accept: "Zmieñ",
                cancel: "Anuluj",
                maxLength: 20) ?? string.Empty;

            if (string.IsNullOrWhiteSpace(newName)) return;

            newName = newName.Trim();

            if (newName == _classGroup.ClassName) return;

            if (_fileService.GetAllClassNames().Contains(newName))
            {
                await DisplayAlert("B³¹d", $"Klasa '{newName}' ju¿ istnieje.", "OK");
                return;
            }

            _fileService.DeleteClass(_classGroup.ClassName);
            _classGroup.ClassName = newName;
            _fileService.SaveClass(_classGroup);
            RefreshView();
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            _fileService.SaveClass(_classGroup);
            await Navigation.PopAsync();
        }
    }
}