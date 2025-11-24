using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;


namespace OOP3.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        public class Teacher
        {
            public string? Name { get; set; }
            public string? Faculty { get; set; }
            public string? Department { get; set; }
            public string? Position { get; set; }
            public Plan? StudyPlan { get; set; }
            public Group? StudentGroup { get; set; }
            [JsonIgnore] public string? FacultyDepartmentAndPosition => $"Faculty: {Faculty}\nDepartment: {Department} \nPosition: {Position}";

        }
        public class Plan
        {
            public string? SubjectName { get; set; }
            public int Hours { get; set; }
            public List<int> Auditorium { get; set; } = new List<int>();
            [JsonIgnore] public string? AudString => string.Join("\n", Auditorium);
            [JsonIgnore] public string? SubjectNameAndHours => $"Name: {SubjectName}\n Hours: {Hours}";
        }
        public class Group
        {
            public string? Name { get; set; }
            public List<string> Students { get; set; } = new List<string>();
            [JsonIgnore] public string StudentsString => string.Join(",\n", Students);
        }

        [ObservableProperty] private string? th_name;
        [ObservableProperty] private string? th_facl;
        [ObservableProperty] private string? th_depr;
        [ObservableProperty] private string? selectedPosition;
        [ObservableProperty] private string? subjName;
        [ObservableProperty] private string? tmphours;
        [ObservableProperty] private string? tmpaudit;
        [ObservableProperty] private string? grpName;
        [ObservableProperty] private string? stud;
        [ObservableProperty] private string? addModalOutput;

        [ObservableProperty] private ObservableCollection<Teacher> teacherList = new ObservableCollection<Teacher>();
        [ObservableProperty] private ObservableCollection<Teacher> chosenTeachers = new ObservableCollection<Teacher>();
        [ObservableProperty] private ObservableCollection<Teacher> filteredTeachers = new();

        [ObservableProperty] private ObservableCollection<string> pickerValues1 = new();
        [ObservableProperty] private ObservableCollection<string> pickerValues2 = new();
        [ObservableProperty] private ObservableCollection<string> pickerValues3 = new();

        [ObservableProperty] private int pickerIndex1 = -1;
        [ObservableProperty] private int pickerIndex2 = -1;
        [ObservableProperty] private int pickerIndex3 = -1;
        private string? selectedValue1;
        private string? selectedValue2;
        private string? selectedValue3;

        public string? SelectedValue1
        {
            get => selectedValue1;
            set
            {

                selectedValue1 = value;
                OnPropertyChanged();
                searchLinq();

            }
        }

        public string? SelectedValue2
        {
            get => selectedValue2;
            set
            {

                selectedValue2 = value;
                OnPropertyChanged();
                searchLinq();

            }
        }

        public string? SelectedValue3
        {
            get => selectedValue3;
            set
            {

                selectedValue3 = value;
                OnPropertyChanged();
                searchLinq();

            }
        }



        private string json_path = "";
        private string? json_serialized = null;
        private int hours = 0;
        private List<int> audit = new List<int>();
        private List<string> students = new List<string>();
        private Teacher slctEditTeacher;
        private Teacher slctDelTeacher;


        [RelayCommand]
        private async Task Delete()
        {
            if (slctDelTeacher == null)
            {
                await Shell.Current.DisplayAlert("Delete data", "Select teacher before deleting", "Ok");
                return;
            }
            bool choice = await Shell.Current.DisplayAlert("Delete data", $"Delete {slctDelTeacher.Name}?", "Yes", "No");
            if (choice)
            {
                TeacherList.Remove(slctDelTeacher);
                FilteredTeachers.Remove(slctDelTeacher);
                if (ChosenTeachers.Contains(slctDelTeacher))
                {
                    ChosenTeachers.Remove(slctDelTeacher);
                }
                if (!TeacherList.Any(t => t.Name == slctDelTeacher.Name))
                    PickerValues1.Remove(slctDelTeacher.Name);

                if (!TeacherList.Any(t => t.Faculty == slctDelTeacher.Faculty))
                    PickerValues2.Remove(slctDelTeacher.Faculty);

                if (!TeacherList.Any(t => t.Department == slctDelTeacher.Department))
                    PickerValues3.Remove(slctDelTeacher.Department);
                slctDelTeacher = null;
            }
        }

        [RelayCommand]
        private async Task Serialize()
        {
            if (TeacherList.Count == 0)
            {
                await Shell.Current.DisplayAlert("Serialize", "No data to serialize", "Ok");
                return;
            }

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                IncludeFields = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            json_serialized = JsonSerializer.Serialize(TeacherList, options);
            await Shell.Current.DisplayAlert("Serialize", "Data successfuly serialized", "Ok");
        }

        [RelayCommand]
        private async Task Export()
        {
            try
            {
                if (json_serialized == null)
                {
                    await Shell.Current.DisplayAlert("Error", "Data is not serialized", "OK");
                    return;
                }

                string fileName = (File.Exists(json_path)) ? Path.GetFileNameWithoutExtension(json_path) + "(New).json" : "JsonFile.json";

                string DesktopPath = Path.Combine(Environment.GetFolderPath(
                                     Environment.SpecialFolder.Desktop), fileName);

                File.WriteAllText(DesktopPath, json_serialized);
                await Shell.Current.DisplayAlert("Export", $"The file was created on your desktop\n Path: {DesktopPath}", "OK");
            }
            catch (Exception e)
            {
                await Shell.Current.DisplayAlert("Error", $"{e.Message}", "Ok");
            }
        }

        [RelayCommand]
        private async Task EditClicked()
        {
            if (slctEditTeacher == null)
            {
                await Shell.Current.DisplayAlert("Edit data", "Select teacher before editing", "Ok");
                return;
            }
            try
            {
                TextParser();
                applyChanges();
            }
            catch (Exception e)
            {
                await Shell.Current.DisplayAlert("Error", $"{e.Message}", "Ok");
            }
        }

        private void applyChanges()
        {


            if (slctEditTeacher == null) return;
            Teacher newTeacher = new Teacher
            {
                Name = Th_name,
                Faculty = Th_facl,
                Department = Th_depr,
                Position = SelectedPosition,
                StudyPlan = new Plan
                {
                    SubjectName = SubjName,
                    Hours = hours,
                    Auditorium = new List<int>(audit)
                },
                StudentGroup = new Group
                {
                    Name = GrpName,
                    Students = new List<string>(students)
                }
            };

            if (newTeacher.Name == null || newTeacher.Name.Trim() == "")
            {
                throw new Exception("Teacher with empty name could exists!");
            }

            int index = TeacherList.IndexOf(slctEditTeacher);
            TeacherList[index] = newTeacher;
            if (FilteredTeachers.Contains(slctEditTeacher))
            {
                int index2 = FilteredTeachers.IndexOf(slctEditTeacher);
                FilteredTeachers[index2] = newTeacher;
            }
            if (ChosenTeachers.Contains(slctEditTeacher))
            {
                int index3 = ChosenTeachers.IndexOf(slctEditTeacher);
                ChosenTeachers[index3] = newTeacher;
            }
            if (PickerValues1.Contains(slctEditTeacher.Name))
            {
                int index3 = PickerValues1.IndexOf(slctEditTeacher.Name);
                PickerValues1[index3] = newTeacher.Name;
            }
            if (PickerValues2.Contains(slctEditTeacher.Faculty))
            {
                int index3 = PickerValues2.IndexOf(slctEditTeacher.Faculty);
                PickerValues2[index3] = newTeacher.Faculty;
            }
            if (PickerValues3.Contains(slctEditTeacher.Department))
            {
                int index3 = PickerValues3.IndexOf(slctEditTeacher.Department);
                PickerValues3[index3] = newTeacher.Department;
            }
            slctEditTeacher = newTeacher;

            ParamClear();
        }

        [RelayCommand]
        private void editchoose(Teacher teacher)
        {
            slctEditTeacher = teacher;
            Th_name = teacher.Name;
            Th_facl = teacher.Faculty;
            Th_depr = teacher.Department;
            SelectedPosition = teacher.Position;
            SubjName = teacher.StudyPlan.SubjectName;
            Tmphours = teacher.StudyPlan.Hours.ToString();
            Tmpaudit = string.Join(" ", teacher.StudyPlan.Auditorium);
            GrpName = teacher.StudentGroup.Name;
            Stud = string.Join(", ", teacher.StudentGroup.Students);
        }

        [RelayCommand]
        private async Task AddClicked()
        {
            try
            {
                TextParser();
                AddData();
                await Shell.Current.DisplayAlert("Added data", "Data was added successful", "Ok");
                ParamClear();
            }
            catch (FormatException)
            {
                await Shell.Current.DisplayAlert("Convertation", "Error, try to entry another numbers in appropriate fields", "Ok");
            }
            catch (Exception e)
            {
                await Shell.Current.DisplayAlert("Error", $"{e.Message}", "Ok");
            }
        }

        [RelayCommand]
        private void Clear()
        {
            ChosenTeachers.Clear();
            PickerIndex1 = -1;
            PickerIndex2 = -1;
            PickerIndex3 = -1;
        }

        [RelayCommand]
        private void ParamClear()
        {
            Th_name = null;
            Th_facl = null;
            Th_depr = null;
            SelectedPosition = null;
            SubjName = null;
            Tmphours = null;
            Tmpaudit = null;
            GrpName = null;
            Stud = null;
            hours = 0;
            audit.Clear();
            students.Clear();
        }


        private void AddData()
        {
            if (Th_name == null || Th_name.Trim() == "")
            {
                throw new Exception("Teacher with empty name could exists!");
            }
            var teacher = new Teacher
            {
                Name = Th_name,
                Faculty = Th_facl,
                Department = Th_depr,
                Position = SelectedPosition,
                StudyPlan = new Plan
                {
                    SubjectName = SubjName,
                    Auditorium = new List<int>(audit),
                    Hours = hours
                },
                StudentGroup = new Group { Name = GrpName, Students = new List<string>(students) }
            };

            if (TeacherList.Count > 0)
            {
                foreach (var item in TeacherList)
                {
                    if (CompareTeacher(teacher))
                    {
                        throw new Exception("Teacher with that parameters already exists");
                    }
                }
            }

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                IncludeFields = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            AddModalOutput = JsonSerializer.Serialize(teacher, options);
            TeacherList.Add(teacher);
            FilteredTeachers.Add(teacher);
            fillPicker(FilteredTeachers);
        }
        private bool CompareTeacher(Teacher teacher)
        {
            return TeacherList.Any(item =>
                item.Name == teacher.Name &&
                item.Faculty == teacher.Faculty &&
                item.Department == teacher.Department &&
                item.Position == teacher.Position &&
                item.StudyPlan.SubjectName == teacher.StudyPlan.SubjectName &&
                item.StudyPlan.Hours == teacher.StudyPlan.Hours &&
                item.StudentGroup.Name == teacher.StudentGroup.Name &&
                item.StudyPlan.Auditorium.SequenceEqual(teacher.StudyPlan.Auditorium) &&
                item.StudentGroup.Students.SequenceEqual(teacher.StudentGroup.Students)
            );
        }

        private void TextParser()
        {
            if (int.TryParse(Tmphours, out int h))
            {
                hours = h;
            }
            else if (Tmphours == null || Tmphours == "")
            {
                hours = 0;
            }
            else
            {
                throw new InvalidCastException("Enter integer in hours field!");
            }

            if (!string.IsNullOrWhiteSpace(Tmpaudit))
            {
                string[] parts = Tmpaudit.Split(' ');
                foreach (var s in parts)
                {
                    if (int.TryParse(s, out int a))
                    {
                        audit.Add(a);
                    }
                    else
                    {
                        throw new InvalidCastException("Enter integer in auditorium field!");
                    }
                }
            }

            if (!string.IsNullOrEmpty(Stud))
            {
                string[] parts = Stud.Split(',');
                foreach (var s in parts)
                {
                    students.Add(s.Trim());
                }
            }
        }


        [RelayCommand]
        private async Task ShowClicked()
        {
            await Shell.Current.DisplayAlert("Information about project", "Project was done by\nStudent\nGroup K-24\nName Surname", "Ok");
        }


        [RelayCommand]
        private async Task Load_JSON()
        {
            try
            {
                var file = await FilePicker.PickAsync(new PickOptions
                {
                    PickerTitle = "Pick JSON File",
                    FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>> { { DevicePlatform.WinUI, new[] { ".json" } } })
                });
                if (file != null)
                {
                    await Shell.Current.DisplayAlert("Success", "Your JSON file was added successfully", "OK");
                    json_path = file.FullPath;
                }

            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Problems in loading file", $"The file couldn't be loaded:\n {ex}", "Ok");
                return;
            }
        }


        [RelayCommand]
        private async Task OpenAddModalWin()
        {
            await Shell.Current.Navigation.PushModalAsync(new AddModalWindow(this));
        }

        [RelayCommand]
        private async Task OpenEditModalWin()
        {
            if (TeacherList.Count == 0)
            {
                await Shell.Current.DisplayAlert("Data editing", "No data to edit", "OK");
                return;
            }
            await Shell.Current.Navigation.PushModalAsync(new EditModalWindow(this));
        }

        [RelayCommand]
        private async Task CloseModalWin()
        {
            await Shell.Current.Navigation.PopModalAsync();
            ParamClear();
        }


        [RelayCommand]
        private async Task Exit()
        {
            bool choice = await Shell.Current.DisplayAlert("Exit message", "Exit program?", "Yes", "No");
            if (choice)
            {
                Application.Current?.Quit();
            }
        }

        [RelayCommand]
        private async Task Deserialize()
        {
            bool choice = await Shell.Current.DisplayAlert("Warning", "Added data before deserialization will be lost!", "OK", "No");
            if (!choice)
            {
                return;
            }

            if (!File.Exists(json_path))
            {
                await Shell.Current.DisplayAlert("Error", "The file path is non-valid", "OK");
                return;
            }
            try
            {
                using (FileStream fs = new FileStream(json_path, FileMode.Open, FileAccess.Read))
                {
                    var teachers = await JsonSerializer.DeserializeAsync<ObservableCollection<Teacher>>(fs);
                    if (teachers == null)
                    {
                        await Shell.Current.DisplayAlert("Error", "Json file is empty. Please, try again!", "OK");
                        return;
                    }
                    TeacherList = teachers;
                    FilteredTeachers = new ObservableCollection<Teacher>(teachers);
                    await Shell.Current.DisplayAlert("Success", "JSON file was deserialized successfully", "OK");
                    fillPicker(TeacherList);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Deserialization error:\n{ex.Message}", "OK");
            }
        }

        private void fillPicker(ObservableCollection<Teacher> TeacherList)
        {
            foreach (var teacher in TeacherList)
            {
                if (!string.IsNullOrEmpty(teacher.Name) && !PickerValues1.Contains(teacher.Name))
                {
                    PickerValues1.Add(teacher.Name);
                }
                if (!string.IsNullOrEmpty(teacher.Faculty) && !PickerValues2.Contains(teacher.Faculty))
                {
                    PickerValues2.Add(teacher.Faculty);
                }
                if (!string.IsNullOrEmpty(teacher.Department) && !PickerValues3.Contains(teacher.Department))
                {
                    PickerValues3.Add(teacher.Department);
                }
            }
        }


        [RelayCommand]
        private async Task chooseTeacher(Teacher teacher)
        {
            if (TeacherList.Count != 0)
            {
                if (teacher != null)
                {
                    if (!ChosenTeachers.Contains(teacher))
                    {
                        ChosenTeachers.Add(teacher);
                    }
                    else
                    {
                        slctDelTeacher = teacher;

                    }
                }
            }
        }

        private async Task searchLinq()
        {
            if (TeacherList == null || TeacherList.Count == 0)
                return;

            var rightTeachers = TeacherList.Where(t =>
                (string.IsNullOrEmpty(SelectedValue1) || t.Name == SelectedValue1) &&
                (string.IsNullOrEmpty(SelectedValue2) || t.Faculty == SelectedValue2) &&
                (string.IsNullOrEmpty(SelectedValue3) || t.Department == SelectedValue3)
            );

            FilteredTeachers.Clear();
            foreach (var teacher in rightTeachers)
                FilteredTeachers.Add(teacher);
            if (FilteredTeachers.Count == 0)
            {
                await Shell.Current.DisplayAlert("Error", "There is no such element in your JSON file. Please, try again!", "OK");
                PickerIndex1 = -1;
                PickerIndex2 = -1;
                PickerIndex3 = -1;
            }
        }
    }
}