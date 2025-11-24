namespace lab2
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
            this.actions.Dispose();
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.Save = new System.Windows.Forms.Button();
            this.Sure = new System.Windows.Forms.CheckBox();
            this.DisciplineName = new System.Windows.Forms.TextBox();
            this.IDK = new System.Windows.Forms.ListBox();
            this.Easy = new System.Windows.Forms.RadioButton();
            this.Normal = new System.Windows.Forms.RadioButton();
            this.Hard = new System.Windows.Forms.RadioButton();
            this.Insane = new System.Windows.Forms.RadioButton();
            this.Result = new System.Windows.Forms.RichTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Examination = new System.Windows.Forms.CheckedListBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.Difficulty = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.trackBar1 = new System.Windows.Forms.TrackBar();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.NewTeacher = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.SearchBox = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.SearchResults = new System.Windows.Forms.ListBox();
            this.label12 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.Index = new System.Windows.Forms.TextBox();
            this.SaveSearch = new System.Windows.Forms.Button();
            this.RestoreSearch = new System.Windows.Forms.Button();
            this.About = new System.Windows.Forms.Button();
            this.Campus = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.Cafedra = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.Context = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ContextSearch = new System.Windows.Forms.ToolStripMenuItem();
            this.SearchContext = new System.Windows.Forms.ToolStripTextBox();
            this.SortContext = new System.Windows.Forms.ToolStripMenuItem();
            this.CampusContext = new System.Windows.Forms.ToolStripComboBox();
            this.CafedraContext = new System.Windows.Forms.ToolStripTextBox();
            this.Clear = new System.Windows.Forms.ToolStripMenuItem();
            this.Back = new System.Windows.Forms.ToolStripMenuItem();
            this.Redo = new System.Windows.Forms.ToolStripMenuItem();
            this.label15 = new System.Windows.Forms.Label();
            this.StatusName = new System.Windows.Forms.Label();
            this.StatusTime = new System.Windows.Forms.Label();
            this.Difficulty.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).BeginInit();
            this.Context.SuspendLayout();
            this.SuspendLayout();
            // 
            // Save
            // 
            this.Save.Location = new System.Drawing.Point(959, 373);
            this.Save.Name = "Save";
            this.Save.Size = new System.Drawing.Size(94, 23);
            this.Save.TabIndex = 0;
            this.Save.Text = "Сохранить";
            this.Save.UseVisualStyleBackColor = true;
            this.Save.Click += new System.EventHandler(this.Save_click);
            // 
            // Sure
            // 
            this.Sure.AutoSize = true;
            this.Sure.Location = new System.Drawing.Point(959, 329);
            this.Sure.Name = "Sure";
            this.Sure.Size = new System.Drawing.Size(94, 20);
            this.Sure.TabIndex = 1;
            this.Sure.Text = "Уверены?";
            this.Sure.UseVisualStyleBackColor = true;
            this.Sure.CheckedChanged += new System.EventHandler(this.Sure_CheckedChanged);
            // 
            // DisciplineName
            // 
            this.DisciplineName.Location = new System.Drawing.Point(77, 64);
            this.DisciplineName.Name = "DisciplineName";
            this.DisciplineName.Size = new System.Drawing.Size(244, 22);
            this.DisciplineName.TabIndex = 2;
            this.DisciplineName.TextChanged += new System.EventHandler(this.DisciplineName_TextChanged);
            // 
            // IDK
            // 
            this.IDK.FormattingEnabled = true;
            this.IDK.ItemHeight = 16;
            this.IDK.Items.AddRange(new object[] {
            "Мущук Артур Николаевич",
            "Наркевич Аделина Сергеевна",
            "Белодед Николай Иванович"});
            this.IDK.Location = new System.Drawing.Point(369, 68);
            this.IDK.Name = "IDK";
            this.IDK.Size = new System.Drawing.Size(279, 100);
            this.IDK.TabIndex = 3;
            // 
            // Easy
            // 
            this.Easy.AutoSize = true;
            this.Easy.Location = new System.Drawing.Point(0, 21);
            this.Easy.Name = "Easy";
            this.Easy.Size = new System.Drawing.Size(84, 20);
            this.Easy.TabIndex = 4;
            this.Easy.TabStop = true;
            this.Easy.Text = "Простой";
            this.Easy.UseVisualStyleBackColor = true;
            this.Easy.Click += new System.EventHandler(this.Difficulty_Click);
            // 
            // Normal
            // 
            this.Normal.AutoSize = true;
            this.Normal.Location = new System.Drawing.Point(0, 47);
            this.Normal.Name = "Normal";
            this.Normal.Size = new System.Drawing.Size(111, 20);
            this.Normal.TabIndex = 5;
            this.Normal.TabStop = true;
            this.Normal.Text = "Нормальный";
            this.Normal.UseVisualStyleBackColor = true;
            this.Normal.Click += new System.EventHandler(this.Difficulty_Click);
            // 
            // Hard
            // 
            this.Hard.AutoSize = true;
            this.Hard.Location = new System.Drawing.Point(0, 73);
            this.Hard.Name = "Hard";
            this.Hard.Size = new System.Drawing.Size(87, 20);
            this.Hard.TabIndex = 6;
            this.Hard.TabStop = true;
            this.Hard.Text = "Сложный";
            this.Hard.UseVisualStyleBackColor = true;
            this.Hard.Click += new System.EventHandler(this.Difficulty_Click);
            // 
            // Insane
            // 
            this.Insane.AutoSize = true;
            this.Insane.Location = new System.Drawing.Point(0, 99);
            this.Insane.Name = "Insane";
            this.Insane.Size = new System.Drawing.Size(95, 20);
            this.Insane.TabIndex = 7;
            this.Insane.TabStop = true;
            this.Insane.Text = "Безумный";
            this.Insane.UseVisualStyleBackColor = true;
            this.Insane.Click += new System.EventHandler(this.Difficulty_Click);
            // 
            // Result
            // 
            this.Result.Location = new System.Drawing.Point(959, 68);
            this.Result.Name = "Result";
            this.Result.ReadOnly = true;
            this.Result.Size = new System.Drawing.Size(171, 238);
            this.Result.TabIndex = 8;
            this.Result.Text = "";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(959, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 16);
            this.label1.TabIndex = 9;
            this.label1.Text = "Результат";
            // 
            // Examination
            // 
            this.Examination.FormattingEnabled = true;
            this.Examination.Items.AddRange(new object[] {
            "Зачет",
            "Экзамен"});
            this.Examination.Location = new System.Drawing.Point(528, 416);
            this.Examination.Name = "Examination";
            this.Examination.Size = new System.Drawing.Size(120, 89);
            this.Examination.TabIndex = 11;
            this.Examination.SelectedIndexChanged += new System.EventHandler(this.Examination_SelectedIndexChanged);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(682, 68);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 22);
            this.dateTimePicker1.TabIndex = 12;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // Difficulty
            // 
            this.Difficulty.Controls.Add(this.Easy);
            this.Difficulty.Controls.Add(this.Normal);
            this.Difficulty.Controls.Add(this.Hard);
            this.Difficulty.Controls.Add(this.Insane);
            this.Difficulty.Location = new System.Drawing.Point(372, 369);
            this.Difficulty.Name = "Difficulty";
            this.Difficulty.Size = new System.Drawing.Size(120, 136);
            this.Difficulty.TabIndex = 13;
            this.Difficulty.TabStop = false;
            this.Difficulty.Text = "Сложность";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(77, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(156, 16);
            this.label2.TabIndex = 14;
            this.label2.Text = "Название дисциплины";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(682, 44);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(125, 16);
            this.label3.TabIndex = 15;
            this.label3.Text = "Когда начинается";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(369, 43);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(111, 16);
            this.label4.TabIndex = 16;
            this.label4.Text = "Преподаватель";
            // 
            // trackBar1
            // 
            this.trackBar1.LargeChange = 1;
            this.trackBar1.Location = new System.Drawing.Point(679, 124);
            this.trackBar1.Maximum = 4;
            this.trackBar1.Minimum = 1;
            this.trackBar1.Name = "trackBar1";
            this.trackBar1.Size = new System.Drawing.Size(165, 56);
            this.trackBar1.TabIndex = 17;
            this.trackBar1.Value = 1;
            this.trackBar1.ValueChanged += new System.EventHandler(this.trackBar1_ValueChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(679, 102);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(135, 16);
            this.label5.TabIndex = 18;
            this.label5.Text = "Количество лекций";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(682, 174);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(21, 16);
            this.label6.TabIndex = 19;
            this.label6.Text = "12";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(728, 175);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(21, 16);
            this.label7.TabIndex = 20;
            this.label7.Text = "14";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(771, 175);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(21, 16);
            this.label8.TabIndex = 21;
            this.label8.Text = "16";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(815, 175);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(21, 16);
            this.label9.TabIndex = 22;
            this.label9.Text = "18";
            // 
            // NewTeacher
            // 
            this.NewTeacher.Location = new System.Drawing.Point(77, 215);
            this.NewTeacher.Multiline = true;
            this.NewTeacher.Name = "NewTeacher";
            this.NewTeacher.Size = new System.Drawing.Size(244, 148);
            this.NewTeacher.TabIndex = 25;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(74, 161);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(175, 16);
            this.label10.TabIndex = 26;
            this.label10.Text = "Добавить преподавателя";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(77, 369);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(102, 23);
            this.button2.TabIndex = 27;
            this.button2.Text = "Добавить";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.AddTeacher);
            // 
            // SearchBox
            // 
            this.SearchBox.Location = new System.Drawing.Point(369, 175);
            this.SearchBox.Name = "SearchBox";
            this.SearchBox.Size = new System.Drawing.Size(215, 22);
            this.SearchBox.TabIndex = 28;
            this.SearchBox.TextChanged += new System.EventHandler(this.Search);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(591, 175);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(47, 16);
            this.label11.TabIndex = 29;
            this.label11.Text = "Поиск";
            // 
            // SearchResults
            // 
            this.SearchResults.FormattingEnabled = true;
            this.SearchResults.ItemHeight = 16;
            this.SearchResults.Location = new System.Drawing.Point(369, 215);
            this.SearchResults.Name = "SearchResults";
            this.SearchResults.Size = new System.Drawing.Size(279, 100);
            this.SearchResults.TabIndex = 30;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(74, 191);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(199, 16);
            this.label12.TabIndex = 31;
            this.label12.Text = "Факультет, ФИО, кафедра x-y";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(679, 412);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(89, 93);
            this.button1.TabIndex = 32;
            this.button1.Text = "Прочесть по индексу";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Check_click);
            // 
            // Index
            // 
            this.Index.Location = new System.Drawing.Point(774, 447);
            this.Index.Name = "Index";
            this.Index.Size = new System.Drawing.Size(100, 22);
            this.Index.TabIndex = 33;
            // 
            // SaveSearch
            // 
            this.SaveSearch.Location = new System.Drawing.Point(372, 322);
            this.SaveSearch.Name = "SaveSearch";
            this.SaveSearch.Size = new System.Drawing.Size(108, 23);
            this.SaveSearch.TabIndex = 34;
            this.SaveSearch.Text = "Сохранить";
            this.SaveSearch.UseVisualStyleBackColor = true;
            this.SaveSearch.Click += new System.EventHandler(this.SaveSearch_Click);
            // 
            // RestoreSearch
            // 
            this.RestoreSearch.Location = new System.Drawing.Point(528, 322);
            this.RestoreSearch.Name = "RestoreSearch";
            this.RestoreSearch.Size = new System.Drawing.Size(120, 23);
            this.RestoreSearch.TabIndex = 35;
            this.RestoreSearch.Text = "Восстановить";
            this.RestoreSearch.UseVisualStyleBackColor = true;
            this.RestoreSearch.Click += new System.EventHandler(this.RestoreSearch_Click);
            // 
            // About
            // 
            this.About.Location = new System.Drawing.Point(959, 481);
            this.About.Name = "About";
            this.About.Size = new System.Drawing.Size(126, 23);
            this.About.TabIndex = 36;
            this.About.Text = "О программе";
            this.About.UseVisualStyleBackColor = true;
            this.About.Click += new System.EventHandler(this.About_Click);
            // 
            // Campus
            // 
            this.Campus.FormattingEnabled = true;
            this.Campus.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5"});
            this.Campus.Location = new System.Drawing.Point(679, 215);
            this.Campus.Name = "Campus";
            this.Campus.Size = new System.Drawing.Size(54, 24);
            this.Campus.TabIndex = 37;
            this.Campus.TextChanged += new System.EventHandler(this.Sort_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(739, 218);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(54, 16);
            this.label13.TabIndex = 38;
            this.label13.Text = "Корпус";
            // 
            // Cafedra
            // 
            this.Cafedra.Location = new System.Drawing.Point(679, 246);
            this.Cafedra.Name = "Cafedra";
            this.Cafedra.Size = new System.Drawing.Size(54, 22);
            this.Cafedra.TabIndex = 39;
            this.Cafedra.TextChanged += new System.EventHandler(this.Sort_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(739, 249);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(66, 16);
            this.label14.TabIndex = 40;
            this.label14.Text = "Кафедра";
            // 
            // Context
            // 
            this.Context.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.Context.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ContextSearch,
            this.SortContext,
            this.Clear,
            this.Back,
            this.Redo});
            this.Context.Name = "Context";
            this.Context.Size = new System.Drawing.Size(169, 124);
            // 
            // ContextSearch
            // 
            this.ContextSearch.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SearchContext});
            this.ContextSearch.Name = "ContextSearch";
            this.ContextSearch.Size = new System.Drawing.Size(168, 24);
            this.ContextSearch.Text = "Поиск";
            // 
            // SearchContext
            // 
            this.SearchContext.Name = "SearchContext";
            this.SearchContext.Size = new System.Drawing.Size(100, 27);
            this.SearchContext.TextChanged += new System.EventHandler(this.SearchContext_TextChanged);
            // 
            // SortContext
            // 
            this.SortContext.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.CampusContext,
            this.CafedraContext});
            this.SortContext.Name = "SortContext";
            this.SortContext.Size = new System.Drawing.Size(168, 24);
            this.SortContext.Text = "Сортировать";
            // 
            // CampusContext
            // 
            this.CampusContext.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5"});
            this.CampusContext.Name = "CampusContext";
            this.CampusContext.Size = new System.Drawing.Size(121, 28);
            this.CampusContext.SelectedIndexChanged += new System.EventHandler(this.CampusContext_SelectedIndexChanged);
            // 
            // CafedraContext
            // 
            this.CafedraContext.Name = "CafedraContext";
            this.CafedraContext.Size = new System.Drawing.Size(100, 27);
            this.CafedraContext.TextChanged += new System.EventHandler(this.CafedraContext_TextChanged);
            // 
            // Clear
            // 
            this.Clear.Name = "Clear";
            this.Clear.Size = new System.Drawing.Size(168, 24);
            this.Clear.Text = "Очистить";
            this.Clear.Click += new System.EventHandler(this.Clear_Click);
            // 
            // Back
            // 
            this.Back.Name = "Back";
            this.Back.Size = new System.Drawing.Size(168, 24);
            this.Back.Text = "Назад";
            this.Back.Click += new System.EventHandler(this.Back_Click);
            // 
            // Redo
            // 
            this.Redo.Name = "Redo";
            this.Redo.Size = new System.Drawing.Size(168, 24);
            this.Redo.Text = "Вернуть";
            this.Redo.Click += new System.EventHandler(this.Redo_Click);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(13, 445);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(151, 16);
            this.label15.TabIndex = 41;
            this.label15.Text = "Последнее состояние";
            // 
            // StatusName
            // 
            this.StatusName.AutoSize = true;
            this.StatusName.Location = new System.Drawing.Point(13, 468);
            this.StatusName.Name = "StatusName";
            this.StatusName.Size = new System.Drawing.Size(0, 16);
            this.StatusName.TabIndex = 42;
            // 
            // StatusTime
            // 
            this.StatusTime.AutoSize = true;
            this.StatusTime.Location = new System.Drawing.Point(13, 492);
            this.StatusTime.Name = "StatusTime";
            this.StatusTime.Size = new System.Drawing.Size(0, 16);
            this.StatusTime.TabIndex = 43;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1236, 517);
            this.ContextMenuStrip = this.Context;
            this.Controls.Add(this.StatusTime);
            this.Controls.Add(this.StatusName);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.Cafedra);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.Campus);
            this.Controls.Add(this.About);
            this.Controls.Add(this.RestoreSearch);
            this.Controls.Add(this.SaveSearch);
            this.Controls.Add(this.Index);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.SearchResults);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.SearchBox);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.NewTeacher);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.trackBar1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Difficulty);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.Examination);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Result);
            this.Controls.Add(this.IDK);
            this.Controls.Add(this.DisciplineName);
            this.Controls.Add(this.Sure);
            this.Controls.Add(this.Save);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Activated);
            this.Difficulty.ResumeLayout(false);
            this.Difficulty.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).EndInit();
            this.Context.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Save;
        private System.Windows.Forms.CheckBox Sure;
        private System.Windows.Forms.TextBox DisciplineName;
        private System.Windows.Forms.ListBox IDK;
        private System.Windows.Forms.RadioButton Easy;
        private System.Windows.Forms.RadioButton Normal;
        private System.Windows.Forms.RadioButton Hard;
        private System.Windows.Forms.RadioButton Insane;
        private System.Windows.Forms.RichTextBox Result;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckedListBox Examination;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.GroupBox Difficulty;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TrackBar trackBar1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox NewTeacher;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox SearchBox;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ListBox SearchResults;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox Index;
        private System.Windows.Forms.Button SaveSearch;
        private System.Windows.Forms.Button RestoreSearch;
        private System.Windows.Forms.Button About;
        private System.Windows.Forms.ComboBox Campus;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox Cafedra;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.ContextMenuStrip Context;
        private System.Windows.Forms.ToolStripMenuItem ContextSearch;
        private System.Windows.Forms.ToolStripMenuItem SortContext;
        private System.Windows.Forms.ToolStripMenuItem Clear;
        private System.Windows.Forms.ToolStripMenuItem Back;
        private System.Windows.Forms.ToolStripTextBox SearchContext;
        private System.Windows.Forms.ToolStripComboBox CampusContext;
        private System.Windows.Forms.ToolStripTextBox CafedraContext;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label StatusName;
        private System.Windows.Forms.Label StatusTime;
        private System.Windows.Forms.ToolStripMenuItem Redo;
    }
}

