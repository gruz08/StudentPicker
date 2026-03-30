using StudentPicker.Models;

namespace StudentPicker.Services
{
    public class FileService
    {
        private readonly string _dataDirectory;

        public FileService()
        {
            _dataDirectory = Path.Combine(FileSystem.AppDataDirectory, "Classes");
            Directory.CreateDirectory(_dataDirectory);
        }

        public void SaveClass(ClassGroup classGroup)
        {
            string filePath = GetFilePath(classGroup.ClassName);
            var lines = classGroup.Students
                .Select(s => $"{s.FirstName};{s.LastName}");
            File.WriteAllLines(filePath, lines);
        }

        public ClassGroup? LoadClass(string className)
        {
            string filePath = GetFilePath(className);
            if (!File.Exists(filePath))
                return null;

            var classGroup = new ClassGroup(className);
            var lines = File.ReadAllLines(filePath);

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split(';');
                if (parts.Length == 2)
                    classGroup.Students.Add(new Student(parts[0].Trim(), parts[1].Trim()));
            }

            return classGroup;
        }

        public List<string> GetAllClassNames()
        {
            return Directory.GetFiles(_dataDirectory, "*.txt")
                .Select(f => Path.GetFileNameWithoutExtension(f))
                .OrderBy(n => n)
                .ToList();
        }

        public void DeleteClass(string className)
        {
            string filePath = GetFilePath(className);
            if (File.Exists(filePath))
                File.Delete(filePath);
        }

        public void RenameClass(string oldName, string newName)
        {
            string oldPath = GetFilePath(oldName);
            string newPath = GetFilePath(newName);
            if (File.Exists(oldPath))
                File.Move(oldPath, newPath);
        }

        private string GetFilePath(string className) =>
            Path.Combine(_dataDirectory, $"{className}.txt");
    }
}