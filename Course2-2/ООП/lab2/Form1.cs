using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Runtime.CompilerServices;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;
using System.CodeDom.Compiler;
using Microsoft.AspNetCore.Mvc;
using System.Windows.Forms.VisualStyles;
namespace lab2
{
    enum Status {
        AddedTeacher = 0, 
        SavedDiscipline, 
        SavedSearch, 
        RestoredSearch, 
        Searched, 
        Sorted, 
        ChangedDispiplineName, 
        Cleared, 
        Started, 
        Undo, 
        Redo,
        ChangedAmount,
        ChangedDifficulty,
        ChangedExamination,
        ChangedReadiness,
        ChangedDate
    };

    public partial class Form1 : Form, IDisposable
    {
        private class Actions: IDisposable
        {
            public void Dispose() {
                foreach (var file in directory.GetFiles())
                {
                    File.Delete(file.FullName);
                }
                Directory.Delete("States");
            }
            class Changes
            {
                public Changes(Status status, Form1 form)
                {
                    this.Search = form.SearchBox.Text;
                    this.SortedBy = new Sort(form.Campus.SelectedIndex, form.Cafedra.Text);
                    if (status == Status.AddedTeacher)
                    {
                        this.RevertTeacher = form.teachers[form.teachers.Count - 1];
                    }
                    else this.RevertTeacher = null;
                    this.DisciplineName = form.DisciplineName.Text;
                    try
                    {
                        this.discipline = new Discipline($"Displines/data{form.itteration}.json", File.ReadAllText($"Disciplines/data{form.itteration}.json"));
                    }
                    catch
                    {
                        this.discipline = new Discipline("", "");
                    }
                    try
                    {
                        this.SaveSort = File.ReadAllText("search.json");
                    }
                    catch { }
                    this.status = status;
                    if (form.Easy.Checked) this.Difficulty = 0;
                    if (form.Normal.Checked) this.Difficulty = 1;
                    if (form.Hard.Checked) this.Difficulty = 2;
                    if (form.Insane.Checked) this.Difficulty = 3;
                    this.AmountOfTime = form.trackBar1.Value;
                    if (form.Examination.CheckedIndices.Count > 0) this.ExaminationWay = form.Examination.CheckedIndices[0];
                    else this.ExaminationWay = -1;
                    this.Readiness = form.Sure.Checked;
                    List<string> temp = new List<string>();
                    foreach (var item in form.SearchResults.Items)
                        temp.Add(item.ToString());
                    this.SortRestoration = temp.ToArray();
                    this.date = form.dateTimePicker1.Value;
                }
                public Changes() { }
                public string Search { get; set; }
                public Sort SortedBy { get; set; }
                public Teacher RevertTeacher { get; set; }
                public string DisciplineName { get; set; }
                public Discipline discipline { get; set; }
                public string SaveSort { get; set; }
                public string[] SortRestoration {  get; set; }
                public int Difficulty { get; set; } = -1;
                public int AmountOfTime { get; set; }
                public int ExaminationWay {  get; set; }
                public bool Readiness {  get; set; }
                public DateTime date { get; set; }
                public Status status { get; set; }
                public class Sort
                {
                    public Sort() { }
                    public Sort(int SelectedCampus, string SelectedCafedra)
                    {
                        this.SelectedCafedra = SelectedCafedra;
                        this.SelectedCampus = SelectedCampus;
                    }
                    public int SelectedCampus { get; set; }
                    public string SelectedCafedra { get; set; }
                }
                public class Discipline
                {
                    public Discipline() { }
                    public Discipline(string Path, string Inside)
                    {
                        this.Path = Path;
                        this.Inside = Inside;
                    }
                    public string Path { get; set; }
                    public string Inside { get; set; }
                }
            }
            private DirectoryInfo directory;
            private int max = 0;
            private int index = 0;
            private Form1 Change;
            public Actions(Form1 form)
            {
                this.Change = form;
                directory = Directory.CreateDirectory("States");
                directory.Attributes |= FileAttributes.Hidden;
            }
            private void ApplyChanges(bool redo = false)
            {
                var temp = redo ? -1 : 0;
                this.Change.DisabledEvents = true;
                Changes State = JsonSerializer.Deserialize<Changes>(File.ReadAllText($"States/{index - 1}.json"));
                switch (JsonSerializer.Deserialize<Changes>(File.ReadAllText($"States/{index + temp}.json")).status)
                {
                    case Status.Sorted:
                        {
                            this.Change.Cafedra.Text = State.SortedBy.SelectedCafedra;
                            this.Change.Campus.SelectedIndex = State.SortedBy.SelectedCampus;
                            break;
                        }
                    case Status.SavedDiscipline:
                        if (redo)
                        {
                            File.WriteAllText(State.discipline.Path, State.discipline.Inside);
                        }
                        else
                        {
                            File.Delete($"Discipline/data{this.Change.itteration}.json");
                        }
                        break;
                    case Status.ChangedDispiplineName:
                        this.Change.DisciplineName.Text = State.DisciplineName;
                        break;
                    case Status.Searched:
                        this.Change.SearchBox.Text = State.Search;
                        break;
                    case Status.SavedSearch:
                        {
                            File.WriteAllText("search.json", State.SaveSort);
                            break;
                        }
                    case Status.AddedTeacher:
                        {
                            if (!redo)
                                foreach (var teacher in this.Change.teachers)
                                {
                                    if (teacher.FIO == JsonSerializer.Deserialize<Changes>(File.ReadAllText($"States/{index}.json")).RevertTeacher.FIO)
                                    {
                                        this.Change.teachers.Remove(teacher);
                                        this.Change.IDK.Items.Remove(teacher.FIO);
                                        break;
                                    }
                                }
                            else
                            {
                                this.Change.teachers.Add(State.RevertTeacher);
                                this.Change.IDK.Items.Add(State.RevertTeacher.FIO);
                            }
                            break;
                        }
                    case Status.ChangedAmount:
                        {
                            this.Change.trackBar1.Value = State.AmountOfTime;
                            break;
                        }
                    case Status.ChangedReadiness:
                        this.Change.Sure.Checked = State.Readiness;
                        break;
                    case Status.ChangedExamination:
                        {
                            for (int i = 0; i < this.Change.Examination.Items.Count;i++)
                            {
                                this.Change.Examination.SetItemChecked(i, false);
                            }
                            if (State.ExaminationWay != -1) this.Change.Examination.SetItemChecked(State.ExaminationWay, true);
                            break;
                        }
                    case Status.RestoredSearch:
                        {
                            this.Change.SearchResults.Items.Clear();
                            foreach (var item in State.SortRestoration)
                            {
                                this.Change.SearchResults.Items.Add(item);
                            }
                            break;
                        }
                    case Status.ChangedDifficulty:
                        {
                            this.Change.Easy.Checked = this.Change.Normal.Checked = this.Change.Hard.Checked = this.Change.Insane.Checked = false;
                            switch (State.Difficulty)
                            {
                                case 0: this.Change.Easy.Checked = true; break;
                                case 1: this.Change.Normal.Checked = true; break;
                                case 2: this.Change.Hard.Checked = true; break;
                                case 3: this.Change.Insane.Checked = true; break;
                            }
                            break;
                        }
                    case Status.ChangedDate:
                        {
                            this.Change.dateTimePicker1.Value = State.date;
                            break;
                        }
                }
                this.Change.DisabledEvents = false;
            }
            public void Redo()
            {
                if (index + 1 <= max)
                {
                    index++;
                    ApplyChanges(true);
                }
            }
            public void Undo()
            {
                if (index > 1)
                {
                    index--;
                    ApplyChanges();
                }
            }
            public void SaveChange(Status status) {
                string path = $"States/{index++}.json";
                File.WriteAllText(path, JsonSerializer.Serialize(new Changes(status, this.Change)));
                max = index;
            }
        }


        private class State
        {
            private static string[] Messages = { 
                "Добавлен учитель", 
                "Сохранена дисциплина", 
                "Сохранен запрос", 
                "Восстановлен запрос", 
                "Произведен запрос", 
                "Отсориторовано", 
                "Изменено имя дисциплины", 
                "Очищено", 
                "Запущено", 
                "Возврат", 
                "Отмена",
                "Изменена длительность дисциплины",
                "Изменена сложность дисциплины",
                "Изменен метод оценки",
                "Изменена готовность",
                "Изменена дата"
            };
            public Status state;
            private DateTime time;
            public State(Status state = Status.Started)
            {
                this.state = state;
                this.time = DateTime.Now;
            }

            public string[] GetState()
            {
                string[] strings = new string[2];
                strings[0] = State.Messages[(int)this.state];
                strings[1] = this.time.Hour.ToString() + ':' + this.time.Minute.ToString() + ':' + this.time.Second.ToString();
                return strings;
            }
        }
        private bool Restored = false;
        private bool DisabledEvents = false;
        private List<Teacher> teachers = new List<Teacher>(new Teacher[] {
            new Teacher("ПИ", "Мущук Артур Николаевич", new Auditory(226, 1)),
            new Teacher("ПИ", "Наркевич Аделина Сергеевна", new Auditory(408, 1)),
            new Teacher("ПИ", "Белодед Николай Иванович", new Auditory(226, 1))
        });
        private State lastState;
        protected int itteration = 0;
        private Actions actions;
        public Form1()
        {
            InitializeComponent();
        }
        
        private void ChangeStatus(Status state = Status.Started)
        {
            if (state == Status.Undo) this.actions.Undo();
            if (state == Status.Redo) this.actions.Redo();
            this.lastState = new State(state);
            string[] temp = this.lastState.GetState();
            this.StatusTime.Text = temp[1];
            this.StatusName.Text = temp[0];
            if (!(state == Status.Undo || state == Status.Redo)) this.actions.SaveChange(state);
        }
        private void Save_click(object sender, EventArgs e)
        {
            try
            {
                if (!this.Sure.Checked) throw new Exception("Не уверены, лол");
                if (this.DisciplineName.Text == "")
                    throw new Exception("Введите хоть название дисциплины?");
                Course course = new Course();
                course.name = this.DisciplineName.Text;
                if (this.IDK.SelectedItems.Count == 0 && this.SearchBox.Text == "" && !Restored)
                    throw new Exception("Вы не выбрали преподавателя, кстати");
                else if (this.SearchResults.SelectedItems.Count == 0 && (this.SearchBox.Text != "" || Restored))
                    throw new Exception("Ну раз начали искать, то закончите дело");
                if (this.IDK.SelectedItems.Count != 0)
                    foreach (Teacher t in teachers) { 
                        if (this.IDK.SelectedItem.ToString() == t.FIO)
                            course.teacher = t;
                    }
                else
                    foreach (Teacher t in teachers)
                        if (this.SearchResults.SelectedItem.ToString() == t.FIO)
                                    course.teacher = t;
                if (this.Examination.CheckedItems.Count > 1)
                    throw new Exception("Прости, но студенты не выдержат два одинаковых предмета на сессии");
                if (this.Examination.CheckedItems.Count == 0) 
                    throw new Exception("Это благородно с вашей стороны, но надо проверять студентов на сессии");
                if (this.Examination.CheckedItems[0].ToString() == "Зачет") course.check = Check.Zachet;
                else course.check = Check.Exam;
                if (this.dateTimePicker1.Value.Month != 3 && this.dateTimePicker1.Value.Month != 9)
                    throw new Exception("Да вы что? Заставите детей учится не по обыденному расписанию?");
                course.start = this.dateTimePicker1.Value;
                if (this.Easy.Checked) course.difficulty = Dif.Easy;
                if (this.Normal.Checked) course.difficulty = Dif.Normal;
                if (this.Hard.Checked) course.difficulty = Dif.Hard;
                if (this.Insane.Checked) course.difficulty = Dif.Insane;
                if (course.difficulty == Dif.NoDif)
                    throw new Exception("Оцените хоть как-то сложность данного курса");
                course.Lectures = 10 + 2 * this.trackBar1.Value;
                string s = JsonSerializer.Serialize(course);
                string path = $"Disciplines/data{itteration}.json";
                File.WriteAllText(path, s);
                this.Result.Text = $"Сохранено под имененем: data{itteration++}.json";
                ChangeStatus(Status.SavedDiscipline);
            }
            catch(Exception ex)
            {
                this.Result.Text = ex.Message;
            }
        }

        private void Check_click(object sender, EventArgs e)
        {
            try
            {
                if (this.Index.Text == "")
                    throw new Exception("Ну введите хоть индекс?");
                int index;
                try
                {
                    index = System.Convert.ToInt32(this.Index.Text);
                }
                catch
                {
                    throw new Exception("Ну введите хотя бы число...");
                }
                try
                {
                    string path = $"Disciplines/data{index}.json";
                    this.Result.Text = JsonSerializer.Deserialize<Course>(File.ReadAllText(path)).ToString();
                }
                catch
                {
                    throw new Exception("Видимо ты такого не сохранял");
                }
            }
            catch( Exception ex )
            {
                this.Result.Text = ex.Message;
            }
        }
        public void AddTeacher(Teacher teacher)
        {
            this.teachers.Add(teacher);
        }

        private void AddTeacher(object sender, EventArgs e)
        {
            try
            {
                Regex[] regexes = { new Regex(@"[А-Я]+"), new Regex(@"[А-Я][а-я]+ [А-Я][а-я]+ [А-Я][а-я]+"),
                new Regex(@"\d{1,4}-\d{1}")};

                string[] temp = this.NewTeacher.Text.Split('\n');
                for (int i = 0;i < temp.Length; i++) {
                    if (temp[i].Split('\r')[0] != "") temp[i] = temp[i].Split('\r')[0];
                    else temp[i] = temp[i].Split('\r')[1];
                }
                if (temp.Length != 3)
                    throw new Exception("Не достаточно информации");
                string[] ERRORS = { "Неправильно введена кафедра", "Неправильно введено имя", 
                    "Не введена аудитория по маске: x-x\nx - кабинет\ny - корпус\n" };
                for (int i = 0; i < temp.Length; i++)
                {
                    if (temp[i] != regexes[i].Match(temp[i]).Value)
                        throw new Exception(ERRORS[i]);
                }
                Teacher teacher = new Teacher(temp[0], temp[1],
                new Auditory(System.Convert.ToInt32(temp[2].Split('-')[0]),
                System.Convert.ToInt32(temp[2].Split('-')[1])));
                this.teachers.Add(teacher);
                this.IDK.Items.Add(teacher.FIO);
                ChangeStatus(Status.AddedTeacher);
            }
            catch(Exception ex)
            {
                this.Result.Text = ex.Message;
            }
            
        }
        private bool Same(string s1, string s2)
        {
            bool check = true;
            if (s1.Length > s2.Length) return false;
            for (int i = 0; i < s1.Length && i < s2.Length && check; i++)
                check = s1[i] == s2[i];
            return check;
        }
       
        private void Search(object sender, EventArgs e)
        {
            if (DisabledEvents) return;
            ListBox old = new ListBox();
            foreach(string temp in this.SearchResults.Items)
            {
                old.Items.Add(temp);
            }
            Restored = false;
            string s = this.SearchBox.Text;
            this.SearchContext.Text = this.SearchBox.Text;
            if (s == "")
            {
                this.SearchResults.Items.Clear();
                return;
            }
            this.SearchResults.Items.Clear();
            foreach (Teacher teacher in this.teachers)
            {
                for (int i = 0; i < teacher.FIO.Length; i++)
                {
                    if (s[0] == teacher.FIO[i]) {
                        if (Same(s, teacher.FIO.DivideFrom(i)))
                        {
                            this.SearchResults.Items.Add(teacher.FIO);
                            break;
                        }
                    }
                }
            }
            if (old.Items.Count == this.SearchResults.Items.Count && this.lastState.state == Status.Searched)
            {
                bool check = true;
                for (int i = 0; i < old.Items.Count && check; i++)
                    check = old.Items[i].ToString() == this.SearchResults.Items[i].ToString();
                if (!check) ChangeStatus(Status.Searched);
                return;
            }
            ChangeStatus(Status.Searched);
        }

        private void SaveSearch_Click(object sender, EventArgs e)
        {
            string[] strings = new string[this.SearchResults.Items.Count];
            int index = 0;
            foreach(string item in this.SearchResults.Items)
            {
                strings[index++] = item;
            }
            File.WriteAllText("search.json", JsonSerializer.Serialize(strings));
            ChangeStatus(Status.SavedSearch);
        }

        private void RestoreSearch_Click(object sender, EventArgs e)
        {
            Restored = true;
            string[] strings = JsonSerializer.Deserialize<String[]>(File.ReadAllText("search.json"));
            this.SearchResults.Items.Clear();
            foreach(string s in strings)
            {
                this.SearchResults.Items.Add(s);
            }
            ChangeStatus(Status.RestoredSearch);
        }

        private void About_Click(object sender, EventArgs e)
        {
            Form2 s = new Form2();
            s.Show();
        }

        private void Sort_Click(object sender, EventArgs e)
        {
            if (DisabledEvents) return;
            try
            {
                ListBox old = new ListBox();
                foreach(string s in this.SearchResults.Items)
                {
                    old.Items.Add(s);
                }
                string caf = this.CafedraContext.Text = this.Cafedra.Text;
                if (this.Campus.SelectedIndex == -1)
                {
                    throw new Exception("Выберите из списка корпус");
                }
                this.CampusContext.SelectedIndex = this.Campus.SelectedIndex; 
                int campus = System.Convert.ToInt32(this.Campus.SelectedItem);
                Teacher[] teachers = this.teachers.Where(c => c.audiory.corpus == campus && c.faculty == caf).ToArray();
                this.SearchResults.Items.Clear();
                foreach (Teacher t in teachers)
                {
                    this.SearchResults.Items.Add(t.FIO);
                }
                if (old.Items.Count == this.SearchResults.Items.Count && this.lastState.state == Status.Sorted) {
                    bool check = true;
                    for (int i = 0; i < old.Items.Count; i++)
                    {
                        check = old.Items[i].ToString() == this.SearchResults.Items[i].ToString();
                    }
                    if (!check)
                    {
                        ChangeStatus(Status.Sorted);
                        return;
                    }
                }
                ChangeStatus(Status.Sorted);
            }
            catch (Exception ex)
            {
                this.Result.Text = ex.Message;
            }
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            this.DisciplineName.Text = "";
            this.IDK.SelectedIndex = -1;
            this.SearchBox.Text = "";
            this.Easy.Checked = false;
            this.Normal.Checked = false;
            this.Hard.Checked = false;
            this.Insane.Checked = false;
            this.Examination.Items.Clear();
            this.Examination.Items.Add("Зачет");
            this.Examination.Items.Add("Экзамен");
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.trackBar1.Value = 1;
            this.NewTeacher.Text = "";
            this.Sure.Checked = false;
            ChangeStatus(Status.Cleared);
        }

        private void CampusContext_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.Campus.SelectedIndex = this.CampusContext.SelectedIndex;
        }

        private void CafedraContext_TextChanged(object sender, EventArgs e)
        {
            this.Cafedra.Text = this.CafedraContext.Text;
        }

        private void SearchContext_TextChanged(object sender, EventArgs e)
        {
            this.SearchBox.Text = this.SearchContext.Text;
        }

        private void Form1_Activated(object sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory("Disciplines");
            }
            catch { }
            this.actions = new Actions(this);
            ChangeStatus();
        }

        private void Back_Click(object sender, EventArgs e)
        {
            ChangeStatus(Status.Undo);
        }

        private void Redo_Click(object sender, EventArgs e)
        {
            ChangeStatus(Status.Redo);
        }

        private void DisciplineName_TextChanged(object sender, EventArgs e)
        {
            if (DisabledEvents) return;
            ChangeStatus(Status.ChangedDispiplineName);
        }

        private void trackBar1_ValueChanged(object sender, EventArgs e)
        {
            if (DisabledEvents) return;
            ChangeStatus(Status.ChangedAmount);
        }

        private void Difficulty_Click(object sender, EventArgs e)
        {
            if (DisabledEvents) return;
            ChangeStatus(Status.ChangedDifficulty);
        }

        private void Examination_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DisabledEvents) return;
            ChangeStatus(Status.ChangedExamination);
        }

        private void Sure_CheckedChanged(object sender, EventArgs e)
        {
            if (DisabledEvents) return;
            ChangeStatus(Status.ChangedReadiness);
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            if (DisabledEvents) return;
            ChangeStatus(Status.ChangedDate);
        }
    }
    static class StringExtension
    {
        public static string DivideFrom(this string s1, int s)
        {
            string temp = "";
            for (int i = s; i < s1.Length; i++)
                temp += s1[i];
            return temp;
        }
    }
}
public struct Auditory
{
    [Range (100, 599, ErrorMessage = "Подвал и крышу не используем")]
    public int place { get; set; }
    [Range (1,5, ErrorMessage = "Нет столько корпусов")]
    public int corpus { get; set; }
    public Auditory(int place = 0, int corpus = 0) { this.place = place; this.corpus = corpus; }
    public override string ToString()
    {
        return place.ToString() + '-' + corpus;
    }
}
public class Teacher
{
    public string faculty { get; set; }
    [RegularExpression(@"[А-Я][а-я]+ [А-Я][а-я]+ [А-Я][а-я]+")]

    public string FIO { get; set; }
    public Auditory audiory { get; set; }
    public Teacher(string faculty = "", string fIO = "", Auditory audiory = new Auditory())
    {
        this.faculty = faculty;
        FIO = fIO;
        this.audiory = audiory;
    }
    public override string ToString()
    {
        return "Кафедра: " + faculty + '\n' + "ФИО: " + FIO + "\n" + "Аудитория: " + audiory.ToString();
    }
}

enum Dif { NoDif = 0, Easy = 1, Normal, Hard, Insane }
enum Check { Exam = 0, Zachet = 1}
class Course
{
    public string name { get; set; }
    public Teacher teacher { get; set; }
    public System.DateTime start { get; set; }
    public Dif difficulty { get; set; }
    public Check check { get; set; }
    public int Lectures { get; set; }
    public Course()
    {
        difficulty = Dif.NoDif;
    }
    public override string ToString()
    {
        string result = "";
        result += "Дисциплина: " + name + '\n';
        result += "Преподаватель:\n" + teacher.ToString() + '\n';
        string[] s = { "Простой", "Нормальный", "Сложный", "Безумный" };
        result += "Начало: " + start.Month + '.' + start.Day + '\n';
        result += "Сложность: " + s[(int)difficulty - 1] + '\n';
        result += System.Convert.ToBoolean(check) ? "Зачет\n" : "Экзамен\n";
        result += "Лекций: " + Lectures;
        return result;
    }
}