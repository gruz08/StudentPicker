using StudentPicker.Models;
using StudentPicker.Services;

namespace StudentPicker.Views
{
    public partial class MainPage : ContentPage
    {
        private readonly FileService _fileService;
        private ClassGroup _currentClass;

        public MainPage(FileService fileService)
        {
            InitializeComponent();
            _fileService = fileService;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            RefreshClassList();
        }

        private void RefreshClassList()
        {
            var names = _fileService.GetAllClassNames();
            string previousSelection = ClassPicker.SelectedItem as string ?? string.Empty;

            ClassPicker.Items.Clear();
            foreach (var name in names)
                ClassPicker.Items.Add(name);

            if (!string.IsNullOrEmpty(previousSelection) && ClassPicker.Items.Contains(previousSelection))
                ClassPicker.SelectedItem = previousSelection;
            else
            {
                _currentClass = null;
                StudentListFrame.IsVisible = false;
                ResultFrame.IsVisible = false;
            }
        }

        private void ClassPicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResultFrame.IsVisible = false;

            if (ClassPicker.SelectedIndex < 0)
            {
                _currentClass = null;
                StudentListFrame.IsVisible = false;
                return;
            }

            string className = ClassPicker.Items[ClassPicker.SelectedIndex];
            _currentClass = _fileService.LoadClass(className);
            LoadStudentList();
        }

        private void LoadStudentList()
        {
            if (_currentClass == null) return;

            StudentListTitle.Text = $"Lista klasy {_currentClass.ClassName} ({_currentClass.Students.Count} uczniów)";
            StudentListView.ItemsSource = _currentClass.Students;
            EmptyLabel.IsVisible = _currentClass.Students.Count == 0;
            StudentListFrame.IsVisible = true;
        }

        private async void OnNewClassClicked(object sender, EventArgs e)
        {
            string className = await DisplayPromptAsync(
                "Nowa klasa",
                "Podaj nazwê klasy (np. 1A, 2B):",
                accept: "Utwórz",
                cancel: "Anuluj",
                maxLength: 20) ?? string.Empty;

            if (string.IsNullOrWhiteSpace(className)) return;

            className = className.Trim();

            if (_fileService.GetAllClassNames().Contains(className))
            {
                await DisplayAlert("B³¹d", $"Klasa '{className}' ju¿ istnieje.", "OK");
                return;
            }

            var newClass = new ClassGroup(className);
            _fileService.SaveClass(newClass);
            RefreshClassList();

            if (ClassPicker.Items.Contains(className))
                ClassPicker.SelectedItem = className;
        }

        private async void OnEditClassClicked(object sender, EventArgs e)
        {
            if (_currentClass == null)
            {
                await DisplayAlert("Informacja", "Najpierw wybierz klasê.", "OK");
                return;
            }

            await Navigation.PushAsync(new EditClassPage(_fileService, _currentClass.ClassName));
        }

        private async void OnDeleteClassClicked(object sender, EventArgs e)
        {
            if (_currentClass == null)
            {
                await DisplayAlert("Informacja", "Najpierw wybierz klasê.", "OK");
                return;
            }

            bool confirmed = await DisplayAlert(
                "Usuñ klasê",
                $"Czy na pewno chcesz usun¹æ klasê '{_currentClass.ClassName}'?",
                "Usuñ", "Anuluj");

            if (!confirmed) return;

            _fileService.DeleteClass(_currentClass.ClassName);
            _currentClass = null;
            ClassPicker.SelectedIndex = -1;
            ResultFrame.IsVisible = false;
            StudentListFrame.IsVisible = false;
            RefreshClassList();
        }

        private async void OnDrawClicked(object sender, EventArgs e)
        {
            if (_currentClass == null)
            {
                await DisplayAlert("Informacja", "Najpierw wybierz klasê.", "OK");
                return;
            }

            if (_currentClass.Students.Count == 0)
            {
                await DisplayAlert("Informacja", "Lista klasy jest pusta. Dodaj uczniów.", "OK");
                return;
            }

            var rng = new Random();
            var picked = _currentClass.Students[rng.Next(_currentClass.Students.Count)];

            ResultLabel.Text = picked.FullName;
            ResultFrame.IsVisible = true;
        }
    }
}