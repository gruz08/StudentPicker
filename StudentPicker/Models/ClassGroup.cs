namespace StudentPicker.Models
{
    public class ClassGroup
    {
        public string ClassName { get; set; } = string.Empty;
        public List<Student> Students { get; set; } = new();

        public ClassGroup() { }

        public ClassGroup(string className)
        {
            ClassName = className;
        }

        public override string ToString() => ClassName;
    }
}