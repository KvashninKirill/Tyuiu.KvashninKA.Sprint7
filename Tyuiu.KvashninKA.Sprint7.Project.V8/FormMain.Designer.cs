namespace Tyuiu.KvashninKA.Sprint7.Project.V8
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStripMain_KKA = new MenuStrip();
            menuFile_KKA = new ToolStripMenuItem();
            menuNew_KKA = new ToolStripMenuItem();
            menuOpen_KKA = new ToolStripMenuItem();
            menuSave_KKA = new ToolStripMenuItem();
            menuSaveAs_KKA = new ToolStripMenuItem();
            menuExit_KKA = new ToolStripMenuItem();
            menuTrips_KKA = new ToolStripMenuItem();
            menuAdd_KKA = new ToolStripMenuItem();
            menuEdit_KKA = new ToolStripMenuItem();
            menuDelete_KKA = new ToolStripMenuItem();
            menuHelp_KKA = new ToolStripMenuItem();
            menuGuide_KKA = new ToolStripMenuItem();
            menuAbout_KKA = new ToolStripMenuItem();
            toolStripTrips_KKA = new ToolStrip();
            buttonOpen_KKA = new ToolStripButton();
            buttonSave_KKA = new ToolStripButton();
            buttonAdd_KKA = new ToolStripButton();
            buttonEdit_KKA = new ToolStripButton();
            buttonDelete_KKA = new ToolStripButton();
            buttonGuide_KKA = new ToolStripButton();
            panelFilter_KKA = new Panel();
            labelSearch_KKA = new Label();
            textBoxSearch_KKA = new TextBox();
            labelDestination_KKA = new Label();
            comboBoxDestination_KKA = new ComboBox();
            buttonReset_KKA = new Button();
            dataGridViewTrips_KKA = new DataGridView();
            panelReport_KKA = new Panel();
            groupBoxChart_KKA = new GroupBox();
            panelChart_KKA = new Panel();
            groupBoxStats_KKA = new GroupBox();
            labelStats_KKA = new Label();
            statusStripFile_KKA = new StatusStrip();
            statusFile_KKA = new ToolStripStatusLabel();
            statusCount_KKA = new ToolStripStatusLabel();
            toolTipInfo_KKA = new ToolTip(components);
            openFileDialogTask_KKA = new OpenFileDialog();
            saveFileDialogTask_KKA = new SaveFileDialog();
            menuStripMain_KKA.SuspendLayout();
            toolStripTrips_KKA.SuspendLayout();
            panelFilter_KKA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTrips_KKA).BeginInit();
            panelReport_KKA.SuspendLayout();
            groupBoxChart_KKA.SuspendLayout();
            groupBoxStats_KKA.SuspendLayout();
            statusStripFile_KKA.SuspendLayout();
            SuspendLayout();
            // 
            // menuStripMain_KKA
            // 
            menuStripMain_KKA.Items.AddRange(new ToolStripItem[] { menuFile_KKA, menuTrips_KKA, menuHelp_KKA });
            menuStripMain_KKA.Location = new Point(0, 0);
            menuStripMain_KKA.Name = "menuStripMain_KKA";
            menuStripMain_KKA.Size = new Size(1140, 24);
            menuStripMain_KKA.TabIndex = 5;
            // 
            // menuFile_KKA
            // 
            menuFile_KKA.DropDownItems.AddRange(new ToolStripItem[] { menuNew_KKA, menuOpen_KKA, menuSave_KKA, menuSaveAs_KKA, menuExit_KKA });
            menuFile_KKA.Name = "menuFile_KKA";
            menuFile_KKA.Size = new Size(48, 20);
            menuFile_KKA.Text = "Файл";
            // 
            // menuNew_KKA
            // 
            menuNew_KKA.Name = "menuNew_KKA";
            menuNew_KKA.ShortcutKeys = Keys.Control | Keys.N;
            menuNew_KKA.Size = new Size(234, 22);
            menuNew_KKA.Text = "Создать";
            menuNew_KKA.ToolTipText = "Новый пустой журнал";
            menuNew_KKA.Click += menuNew_KKA_Click;
            // 
            // menuOpen_KKA
            // 
            menuOpen_KKA.Name = "menuOpen_KKA";
            menuOpen_KKA.ShortcutKeys = Keys.Control | Keys.O;
            menuOpen_KKA.Size = new Size(234, 22);
            menuOpen_KKA.Text = "Открыть";
            menuOpen_KKA.ToolTipText = "Загрузить журнал CSV";
            menuOpen_KKA.Click += buttonOpen_KKA_Click;
            // 
            // menuSave_KKA
            // 
            menuSave_KKA.Name = "menuSave_KKA";
            menuSave_KKA.ShortcutKeys = Keys.Control | Keys.S;
            menuSave_KKA.Size = new Size(234, 22);
            menuSave_KKA.Text = "Сохранить";
            menuSave_KKA.ToolTipText = "Сохранить весь журнал";
            menuSave_KKA.Click += buttonSave_KKA_Click;
            // 
            // menuSaveAs_KKA
            // 
            menuSaveAs_KKA.Name = "menuSaveAs_KKA";
            menuSaveAs_KKA.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
            menuSaveAs_KKA.Size = new Size(234, 22);
            menuSaveAs_KKA.Text = "Сохранить как…";
            menuSaveAs_KKA.ToolTipText = "Записать в другой файл";
            menuSaveAs_KKA.Click += menuSaveAs_KKA_Click;
            // 
            // menuExit_KKA
            // 
            menuExit_KKA.Name = "menuExit_KKA";
            menuExit_KKA.Size = new Size(234, 22);
            menuExit_KKA.Text = "Выход";
            menuExit_KKA.ToolTipText = "Закрыть программу";
            menuExit_KKA.Click += menuExit_KKA_Click;
            // 
            // menuTrips_KKA
            // 
            menuTrips_KKA.DropDownItems.AddRange(new ToolStripItem[] { menuAdd_KKA, menuEdit_KKA, menuDelete_KKA });
            menuTrips_KKA.Name = "menuTrips_KKA";
            menuTrips_KKA.Size = new Size(54, 20);
            menuTrips_KKA.Text = "Рейсы";
            // 
            // menuAdd_KKA
            // 
            menuAdd_KKA.Name = "menuAdd_KKA";
            menuAdd_KKA.ShortcutKeys = Keys.Insert;
            menuAdd_KKA.Size = new Size(162, 22);
            menuAdd_KKA.Text = "Добавить";
            menuAdd_KKA.ToolTipText = "Внести новый рейс";
            menuAdd_KKA.Click += buttonAdd_KKA_Click;
            // 
            // menuEdit_KKA
            // 
            menuEdit_KKA.Name = "menuEdit_KKA";
            menuEdit_KKA.ShortcutKeys = Keys.F2;
            menuEdit_KKA.Size = new Size(162, 22);
            menuEdit_KKA.Text = "Изменить";
            menuEdit_KKA.ToolTipText = "Изменить выбранный рейс";
            menuEdit_KKA.Click += buttonEdit_KKA_Click;
            // 
            // menuDelete_KKA
            // 
            menuDelete_KKA.Name = "menuDelete_KKA";
            menuDelete_KKA.ShortcutKeys = Keys.Delete;
            menuDelete_KKA.Size = new Size(162, 22);
            menuDelete_KKA.Text = "Удалить";
            menuDelete_KKA.ToolTipText = "Удалить выбранный рейс";
            menuDelete_KKA.Click += buttonDelete_KKA_Click;
            // 
            // menuHelp_KKA
            // 
            menuHelp_KKA.DropDownItems.AddRange(new ToolStripItem[] { menuGuide_KKA, menuAbout_KKA });
            menuHelp_KKA.Name = "menuHelp_KKA";
            menuHelp_KKA.Size = new Size(65, 20);
            menuHelp_KKA.Text = "Справка";
            // 
            // menuGuide_KKA
            // 
            menuGuide_KKA.Name = "menuGuide_KKA";
            menuGuide_KKA.ShortcutKeys = Keys.F1;
            menuGuide_KKA.Size = new Size(162, 22);
            menuGuide_KKA.Text = "Руководство";
            menuGuide_KKA.ToolTipText = "Как работать с журналом";
            menuGuide_KKA.Click += buttonGuide_KKA_Click;
            // 
            // menuAbout_KKA
            // 
            menuAbout_KKA.Name = "menuAbout_KKA";
            menuAbout_KKA.Size = new Size(162, 22);
            menuAbout_KKA.Text = "О программе";
            menuAbout_KKA.ToolTipText = "Сведения о разработчике";
            menuAbout_KKA.Click += menuAbout_KKA_Click;
            // 
            // toolStripTrips_KKA
            // 
            toolStripTrips_KKA.BackColor = Color.FromArgb(232, 240, 248);
            toolStripTrips_KKA.GripStyle = ToolStripGripStyle.Hidden;
            toolStripTrips_KKA.Items.AddRange(new ToolStripItem[] { buttonOpen_KKA, buttonSave_KKA, buttonAdd_KKA, buttonEdit_KKA, buttonDelete_KKA, buttonGuide_KKA });
            toolStripTrips_KKA.Location = new Point(0, 24);
            toolStripTrips_KKA.Name = "toolStripTrips_KKA";
            toolStripTrips_KKA.Padding = new Padding(8, 5, 8, 5);
            toolStripTrips_KKA.Size = new Size(1140, 42);
            toolStripTrips_KKA.TabIndex = 6;
            // 
            // buttonOpen_KKA
            // 
            buttonOpen_KKA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            buttonOpen_KKA.Name = "buttonOpen_KKA";
            buttonOpen_KKA.Padding = new Padding(9, 5, 9, 5);
            buttonOpen_KKA.Size = new Size(76, 29);
            buttonOpen_KKA.Text = "Открыть";
            buttonOpen_KKA.ToolTipText = "Загрузить журнал CSV";
            buttonOpen_KKA.Click += buttonOpen_KKA_Click;
            // 
            // buttonSave_KKA
            // 
            buttonSave_KKA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            buttonSave_KKA.Name = "buttonSave_KKA";
            buttonSave_KKA.Padding = new Padding(9, 5, 9, 5);
            buttonSave_KKA.Size = new Size(87, 29);
            buttonSave_KKA.Text = "Сохранить";
            buttonSave_KKA.ToolTipText = "Сохранить весь журнал";
            buttonSave_KKA.Click += buttonSave_KKA_Click;
            // 
            // buttonAdd_KKA
            // 
            buttonAdd_KKA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            buttonAdd_KKA.Name = "buttonAdd_KKA";
            buttonAdd_KKA.Padding = new Padding(9, 5, 9, 5);
            buttonAdd_KKA.Size = new Size(81, 29);
            buttonAdd_KKA.Text = "Добавить";
            buttonAdd_KKA.ToolTipText = "Внести новый рейс";
            buttonAdd_KKA.Click += buttonAdd_KKA_Click;
            // 
            // buttonEdit_KKA
            // 
            buttonEdit_KKA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            buttonEdit_KKA.Name = "buttonEdit_KKA";
            buttonEdit_KKA.Padding = new Padding(9, 5, 9, 5);
            buttonEdit_KKA.Size = new Size(83, 29);
            buttonEdit_KKA.Text = "Изменить";
            buttonEdit_KKA.ToolTipText = "Изменить выбранный рейс";
            buttonEdit_KKA.Click += buttonEdit_KKA_Click;
            // 
            // buttonDelete_KKA
            // 
            buttonDelete_KKA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            buttonDelete_KKA.Name = "buttonDelete_KKA";
            buttonDelete_KKA.Padding = new Padding(9, 5, 9, 5);
            buttonDelete_KKA.Size = new Size(73, 29);
            buttonDelete_KKA.Text = "Удалить";
            buttonDelete_KKA.ToolTipText = "Удалить выбранный рейс";
            buttonDelete_KKA.Click += buttonDelete_KKA_Click;
            // 
            // buttonGuide_KKA
            // 
            buttonGuide_KKA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            buttonGuide_KKA.Name = "buttonGuide_KKA";
            buttonGuide_KKA.Padding = new Padding(9, 5, 9, 5);
            buttonGuide_KKA.Size = new Size(98, 29);
            buttonGuide_KKA.Text = "Руководство";
            buttonGuide_KKA.ToolTipText = "Как работать с журналом";
            buttonGuide_KKA.Click += buttonGuide_KKA_Click;
            // 
            // panelFilter_KKA
            // 
            panelFilter_KKA.Controls.Add(labelSearch_KKA);
            panelFilter_KKA.Controls.Add(textBoxSearch_KKA);
            panelFilter_KKA.Controls.Add(labelDestination_KKA);
            panelFilter_KKA.Controls.Add(comboBoxDestination_KKA);
            panelFilter_KKA.Controls.Add(buttonReset_KKA);
            panelFilter_KKA.Dock = DockStyle.Top;
            panelFilter_KKA.Location = new Point(0, 66);
            panelFilter_KKA.Name = "panelFilter_KKA";
            panelFilter_KKA.Size = new Size(1140, 56);
            panelFilter_KKA.TabIndex = 7;
            // 
            // labelSearch_KKA
            // 
            labelSearch_KKA.Location = new Point(15, 18);
            labelSearch_KKA.Name = "labelSearch_KKA";
            labelSearch_KKA.Size = new Size(52, 23);
            labelSearch_KKA.TabIndex = 0;
            labelSearch_KKA.Text = "Поиск";
            // 
            // textBoxSearch_KKA
            // 
            textBoxSearch_KKA.Location = new Point(68, 15);
            textBoxSearch_KKA.Name = "textBoxSearch_KKA";
            textBoxSearch_KKA.PlaceholderText = "Госномер, марка, водитель, город";
            textBoxSearch_KKA.Size = new Size(305, 23);
            textBoxSearch_KKA.TabIndex = 1;
            textBoxSearch_KKA.TextChanged += textBoxSearch_KKA_TextChanged;
            // 
            // labelDestination_KKA
            // 
            labelDestination_KKA.Location = new Point(394, 18);
            labelDestination_KKA.Name = "labelDestination_KKA";
            labelDestination_KKA.Size = new Size(44, 23);
            labelDestination_KKA.TabIndex = 2;
            labelDestination_KKA.Text = "Куда";
            // 
            // comboBoxDestination_KKA
            // 
            comboBoxDestination_KKA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxDestination_KKA.Location = new Point(441, 15);
            comboBoxDestination_KKA.Name = "comboBoxDestination_KKA";
            comboBoxDestination_KKA.Size = new Size(202, 23);
            comboBoxDestination_KKA.TabIndex = 3;
            comboBoxDestination_KKA.SelectedIndexChanged += comboBoxDestination_KKA_SelectedIndexChanged;
            // 
            // buttonReset_KKA
            // 
            buttonReset_KKA.Location = new Point(657, 12);
            buttonReset_KKA.Name = "buttonReset_KKA";
            buttonReset_KKA.Size = new Size(109, 29);
            buttonReset_KKA.TabIndex = 4;
            buttonReset_KKA.Text = "Сбросить";
            buttonReset_KKA.Click += buttonReset_KKA_Click;
            // 
            // dataGridViewTrips_KKA
            // 
            dataGridViewTrips_KKA.AllowUserToAddRows = false;
            dataGridViewTrips_KKA.AllowUserToDeleteRows = false;
            dataGridViewTrips_KKA.AllowUserToResizeRows = false;
            dataGridViewTrips_KKA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewTrips_KKA.BackgroundColor = Color.White;
            dataGridViewTrips_KKA.BorderStyle = BorderStyle.None;
            dataGridViewTrips_KKA.ColumnHeadersHeight = 35;
            dataGridViewTrips_KKA.Dock = DockStyle.Fill;
            dataGridViewTrips_KKA.GridColor = Color.FromArgb(223, 230, 238);
            dataGridViewTrips_KKA.Location = new Point(0, 122);
            dataGridViewTrips_KKA.MultiSelect = false;
            dataGridViewTrips_KKA.Name = "dataGridViewTrips_KKA";
            dataGridViewTrips_KKA.ReadOnly = true;
            dataGridViewTrips_KKA.RowHeadersVisible = false;
            dataGridViewTrips_KKA.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewTrips_KKA.Size = new Size(1140, 365);
            dataGridViewTrips_KKA.TabIndex = 8;
            dataGridViewTrips_KKA.CellDoubleClick += dataGridViewTrips_KKA_CellDoubleClick;
            dataGridViewTrips_KKA.ColumnHeaderMouseClick += dataGridViewTrips_KKA_ColumnHeaderMouseClick;
            // 
            // panelReport_KKA
            // 
            panelReport_KKA.Controls.Add(groupBoxChart_KKA);
            panelReport_KKA.Controls.Add(groupBoxStats_KKA);
            panelReport_KKA.Dock = DockStyle.Bottom;
            panelReport_KKA.Location = new Point(0, 487);
            panelReport_KKA.Name = "panelReport_KKA";
            panelReport_KKA.Padding = new Padding(12, 6, 12, 8);
            panelReport_KKA.Size = new Size(1140, 203);
            panelReport_KKA.TabIndex = 9;
            // 
            // groupBoxChart_KKA
            // 
            groupBoxChart_KKA.Controls.Add(panelChart_KKA);
            groupBoxChart_KKA.Dock = DockStyle.Fill;
            groupBoxChart_KKA.Location = new Point(305, 6);
            groupBoxChart_KKA.Name = "groupBoxChart_KKA";
            groupBoxChart_KKA.Padding = new Padding(14, 4, 14, 7);
            groupBoxChart_KKA.Size = new Size(823, 189);
            groupBoxChart_KKA.TabIndex = 0;
            groupBoxChart_KKA.TabStop = false;
            groupBoxChart_KKA.Text = "Пробег по пунктам назначения, км  ·  первые 5";
            // 
            // panelChart_KKA
            // 
            panelChart_KKA.Dock = DockStyle.Fill;
            panelChart_KKA.Location = new Point(14, 20);
            panelChart_KKA.Name = "panelChart_KKA";
            panelChart_KKA.Size = new Size(795, 162);
            panelChart_KKA.TabIndex = 0;
            // 
            // groupBoxStats_KKA
            // 
            groupBoxStats_KKA.Controls.Add(labelStats_KKA);
            groupBoxStats_KKA.Dock = DockStyle.Left;
            groupBoxStats_KKA.Location = new Point(12, 6);
            groupBoxStats_KKA.Name = "groupBoxStats_KKA";
            groupBoxStats_KKA.Size = new Size(293, 189);
            groupBoxStats_KKA.TabIndex = 1;
            groupBoxStats_KKA.TabStop = false;
            groupBoxStats_KKA.Text = "Пробег по выбранным рейсам";
            // 
            // labelStats_KKA
            // 
            labelStats_KKA.Font = new Font("Segoe UI", 10F);
            labelStats_KKA.Location = new Point(6, 20);
            labelStats_KKA.Name = "labelStats_KKA";
            labelStats_KKA.Size = new Size(252, 148);
            labelStats_KKA.TabIndex = 0;
            labelStats_KKA.Text = "Рейсов  0";
            // 
            // statusStripFile_KKA
            // 
            statusStripFile_KKA.Items.AddRange(new ToolStripItem[] { statusFile_KKA, statusCount_KKA });
            statusStripFile_KKA.Location = new Point(0, 690);
            statusStripFile_KKA.Name = "statusStripFile_KKA";
            statusStripFile_KKA.Size = new Size(1140, 22);
            statusStripFile_KKA.TabIndex = 6;
            // 
            // statusFile_KKA
            // 
            statusFile_KKA.Name = "statusFile_KKA";
            statusFile_KKA.Size = new Size(1067, 17);
            statusFile_KKA.Spring = true;
            statusFile_KKA.Text = "Новый журнал";
            statusFile_KKA.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // statusCount_KKA
            // 
            statusCount_KKA.Name = "statusCount_KKA";
            statusCount_KKA.Size = new Size(58, 17);
            statusCount_KKA.Text = "Рейсов  0";
            // 
            // openFileDialogTask_KKA
            // 
            openFileDialogTask_KKA.Filter = "Файлы CSV (*.csv)|*.csv|Все файлы (*.*)|*.*";
            openFileDialogTask_KKA.Title = "Открыть файл с рейсами";
            // 
            // saveFileDialogTask_KKA
            // 
            saveFileDialogTask_KKA.DefaultExt = "csv";
            saveFileDialogTask_KKA.FileName = "OutPutFileProjectV8.csv";
            saveFileDialogTask_KKA.Filter = "Файлы CSV (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialogTask_KKA.Title = "Сохранить данные о рейсах";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1140, 712);
            Controls.Add(dataGridViewTrips_KKA);
            Controls.Add(panelReport_KKA);
            Controls.Add(panelFilter_KKA);
            Controls.Add(toolStripTrips_KKA);
            Controls.Add(menuStripMain_KKA);
            Controls.Add(statusStripFile_KKA);
            MinimumSize = new Size(850, 580);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Автотранспортное предприятие  |  Спринт 7  |  Вариант 8  |  Квашнин К. А.";
            FormClosing += FormMain_FormClosing;
            menuStripMain_KKA.ResumeLayout(false);
            menuStripMain_KKA.PerformLayout();
            toolStripTrips_KKA.ResumeLayout(false);
            toolStripTrips_KKA.PerformLayout();
            panelFilter_KKA.ResumeLayout(false);
            panelFilter_KKA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTrips_KKA).EndInit();
            panelReport_KKA.ResumeLayout(false);
            groupBoxChart_KKA.ResumeLayout(false);
            groupBoxStats_KKA.ResumeLayout(false);
            statusStripFile_KKA.ResumeLayout(false);
            statusStripFile_KKA.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStripMain_KKA;
        private ToolStripMenuItem menuFile_KKA;
        private ToolStripMenuItem menuNew_KKA;
        private ToolStripMenuItem menuOpen_KKA;
        private ToolStripMenuItem menuSave_KKA;
        private ToolStripMenuItem menuSaveAs_KKA;
        private ToolStripMenuItem menuExit_KKA;
        private ToolStripMenuItem menuTrips_KKA;
        private ToolStripMenuItem menuAdd_KKA;
        private ToolStripMenuItem menuEdit_KKA;
        private ToolStripMenuItem menuDelete_KKA;
        private ToolStripMenuItem menuHelp_KKA;
        private ToolStripMenuItem menuGuide_KKA;
        private ToolStripMenuItem menuAbout_KKA;
        private ToolStrip toolStripTrips_KKA;
        private ToolStripButton buttonOpen_KKA;
        private ToolStripButton buttonSave_KKA;
        private ToolStripButton buttonAdd_KKA;
        private ToolStripButton buttonEdit_KKA;
        private ToolStripButton buttonDelete_KKA;
        private ToolStripButton buttonGuide_KKA;
        private Panel panelFilter_KKA;
        private Label labelSearch_KKA;
        private TextBox textBoxSearch_KKA;
        private Label labelDestination_KKA;
        private ComboBox comboBoxDestination_KKA;
        private Button buttonReset_KKA;
        private DataGridView dataGridViewTrips_KKA;
        private Panel panelReport_KKA;
        private GroupBox groupBoxChart_KKA;
        private Panel panelChart_KKA;
        private GroupBox groupBoxStats_KKA;
        private Label labelStats_KKA;
        private StatusStrip statusStripFile_KKA;
        private ToolStripStatusLabel statusFile_KKA;
        private ToolStripStatusLabel statusCount_KKA;
        private ToolTip toolTipInfo_KKA;
        private OpenFileDialog openFileDialogTask_KKA;
        private SaveFileDialog saveFileDialogTask_KKA;
    }
}
