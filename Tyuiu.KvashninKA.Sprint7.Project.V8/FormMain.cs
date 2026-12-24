using Tyuiu.KvashninKA.Sprint7.Project.V8.Lib;
using System.Windows.Forms.DataVisualization.Charting;

namespace Tyuiu.KvashninKA.Sprint7.Project.V8
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();

        List<string[]> trips = new List<string[]>();

        string openFilePath = "";

        int sortColumn = -1;
        bool ascending = true;

        bool isChanged = false;

        private readonly Chart chartMileage_KKA = new Chart();
        public FormMain()
        {
            InitializeComponent();

            InitChart();

            SetToolTips();
            SetHotKeys();

            dataGridViewTrips_KKA.RowHeadersVisible = false;

            foreach (DataGridViewColumn column in dataGridViewTrips_KKA.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.Programmatic;
            }

            dataGridViewTrips_KKA.ColumnCount = 10;

            dataGridViewTrips_KKA.Columns[0].Name = "columnDeparture_KKA";
            dataGridViewTrips_KKA.Columns[1].Name = "columnArrival_KKA";
            dataGridViewTrips_KKA.Columns[2].Name = "columnNumber_KKA";
            dataGridViewTrips_KKA.Columns[3].Name = "columnBrand_KKA";
            dataGridViewTrips_KKA.Columns[4].Name = "columnDriver_KKA";
            dataGridViewTrips_KKA.Columns[5].Name = "columnFrom_KKA";
            dataGridViewTrips_KKA.Columns[6].Name = "columnTo_KKA";
            dataGridViewTrips_KKA.Columns[7].Name = "columnDistance_KKA";
            dataGridViewTrips_KKA.Columns[8].Name = "columnCargo_KKA";
            dataGridViewTrips_KKA.Columns[9].Name = "columnFuel_KKA";

            dataGridViewTrips_KKA.Columns[0].HeaderText = "Дата выезда";
            dataGridViewTrips_KKA.Columns[1].HeaderText = "Дата прибытия";
            dataGridViewTrips_KKA.Columns[2].HeaderText = "Госномер";
            dataGridViewTrips_KKA.Columns[3].HeaderText = "Марка";
            dataGridViewTrips_KKA.Columns[4].HeaderText = "Водитель";
            dataGridViewTrips_KKA.Columns[5].HeaderText = "Откуда";
            dataGridViewTrips_KKA.Columns[6].HeaderText = "Куда";
            dataGridViewTrips_KKA.Columns[7].HeaderText = "Пробег, км";
            dataGridViewTrips_KKA.Columns[8].HeaderText = "Груз, т";
            dataGridViewTrips_KKA.Columns[9].HeaderText = "Топливо, л";

            dataGridViewTrips_KKA.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridViewTrips_KKA.AllowUserToAddRows = false;
            dataGridViewTrips_KKA.ReadOnly = true;
            dataGridViewTrips_KKA.RowHeadersVisible = false;

            dataGridViewTrips_KKA.SelectionMode =
    DataGridViewSelectionMode.FullRowSelect;

            dataGridViewTrips_KKA.MultiSelect = false;
        }
        private void buttonOpen_KKA_Click(object? sender, EventArgs e)
        {
            try
            {
                if (openFileDialogTask_KKA.ShowDialog() == DialogResult.OK)
                {
                    if (!ConfirmChanges())
                    {
                        return;
                    }

                    string path = openFileDialogTask_KKA.FileName;

                    List<string[]> data = ds.LoadFromFile(path);

                    ds.GetStatistics(data);

                    trips = data;

                    openFilePath = path;

                    isChanged = false;

                    textBoxSearch_KKA.Clear();

                    LoadDestinations();

                    ApplyFilters();

                    statusFile_KKA.Text = openFilePath;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Ошибка открытия файла",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonSave_KKA_Click(object? sender, EventArgs e)
        {
            if (SaveFile(false))
            {
                MessageBox.Show("Файл успешно сохранён",
                    "Сохранение файла",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        private void ShowStatistics(List<string[]> data)
        {
            decimal[] statistics = ds.GetStatistics(data);

            labelStats_KKA.Text =
                "Количество рейсов: " + data.Count + "\n" +
                "Общий пробег: " + statistics[0] + " км\n" +
                "Средний пробег: " + statistics[1].ToString("F2") + " км\n" +
                "Минимальный пробег: " + statistics[2] + " км\n" +
                "Максимальный пробег: " + statistics[3] + " км";
        }
        
        private void textBoxSearch_KKA_TextChanged(object? sender, EventArgs e)
        {
            ApplyFilters();
        }
        private void LoadDestinations()
        {
            comboBoxDestination_KKA.Items.Clear();

            comboBoxDestination_KKA.Items.Add("Все направления");

            List<string> cities = ds.GetDestinations(trips);

            foreach (string city in cities)
            {
                comboBoxDestination_KKA.Items.Add(city);
            }

            comboBoxDestination_KKA.SelectedIndex = 0;
        }
        private void ApplyFilters()
        {
            string search = textBoxSearch_KKA.Text;

            string city = "";

            if (comboBoxDestination_KKA.SelectedIndex > 0)
            {
                city = comboBoxDestination_KKA.Text;
            }

            List<string[]> result = ds.Search(trips, search);

            result = ds.Filter(result, city);

            if (sortColumn != -1)
            {
                ds.Sort(result, sortColumn, ascending);
            }

            ShowTrips(result);
        }
        private void comboBoxDestination_KKA_SelectedIndexChanged(
    object? sender, EventArgs e)
        {
            ApplyFilters();
        }
        private void buttonReset_KKA_Click(object? sender, EventArgs e)
        {
            textBoxSearch_KKA.Clear();

            if (comboBoxDestination_KKA.Items.Count > 0)
            {
                comboBoxDestination_KKA.SelectedIndex = 0;
            }

            ApplyFilters();
        }
        private void dataGridViewTrips_KKA_ColumnHeaderMouseClick(
    object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.Button != MouseButtons.Left)
            {
                return;
            }

            if (sortColumn == e.ColumnIndex)
            {
                ascending = !ascending;
            }
            else
            {
                sortColumn = e.ColumnIndex;
                ascending = true;
            }

            ApplyFilters();

            foreach (DataGridViewColumn column in dataGridViewTrips_KKA.Columns)
            {
                column.HeaderCell.SortGlyphDirection = SortOrder.None;
            }

            if (ascending)
            {
                dataGridViewTrips_KKA.Columns[sortColumn]
                    .HeaderCell.SortGlyphDirection = SortOrder.Ascending;
            }
            else
            {
                dataGridViewTrips_KKA.Columns[sortColumn]
                    .HeaderCell.SortGlyphDirection = SortOrder.Descending;
            }
        }
        private void buttonAdd_KKA_Click(object? sender, EventArgs e)
        {
            using (FormTrip formTrip_KKA = new FormTrip())
            {
                if (formTrip_KKA.ShowDialog() == DialogResult.OK)
                {
                    trips.Add(formTrip_KKA.Row);

                    isChanged = true;

                    textBoxSearch_KKA.Clear();

                    LoadDestinations();

                    ApplyFilters();

                    MessageBox.Show("Рейс успешно добавлен",
                        "Добавление рейса",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }
        private void buttonEdit_KKA_Click(object? sender, EventArgs e)
        {
            if (dataGridViewTrips_KKA.CurrentRow?.Tag is not string[] selected)
            {
                MessageBox.Show("Выберите рейс для редактирования",
                    "Редактирование",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            try
            {
                int index = trips.IndexOf(selected);

                using (FormTrip formTrip_KKA = new FormTrip())
                {
                    formTrip_KKA.LoadTrip(selected);

                    if (formTrip_KKA.ShowDialog() == DialogResult.OK)
                    {
                        trips[index] = formTrip_KKA.Row;

                        isChanged = true;

                        LoadDestinations();

                        ApplyFilters();

                        MessageBox.Show("Рейс успешно изменён",
                            "Редактирование",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Ошибка редактирования",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void buttonDelete_KKA_Click(object? sender, EventArgs e)
        {
            if (dataGridViewTrips_KKA.CurrentRow?.Tag is not string[] selected)
            {
                MessageBox.Show("Выберите рейс для удаления",
                    "Удаление",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            DialogResult result = MessageBox.Show(
                "Удалить выбранный рейс?\n\n" +
                "Госномер: " + selected[2] + "\n" +
                "Водитель: " + selected[4] + "\n" +
                "Маршрут: " + selected[5] + " - " + selected[6],
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                trips.Remove(selected);

                isChanged = true;

                LoadDestinations();

                ApplyFilters();
            }
        }
        private void dataGridViewTrips_KKA_CellDoubleClick(
    object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                buttonEdit_KKA_Click(sender, EventArgs.Empty);
            }
        }
        private void InitChart()
        {
            chartMileage_KKA.Name = "chartMileage_KKA";

            chartMileage_KKA.Dock = DockStyle.Fill;

            ChartArea area = new ChartArea("areaMileage_KKA");

            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.Enabled = false;

            area.AxisY.Minimum = 0;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.Title = "Пробег, км";

            chartMileage_KKA.ChartAreas.Add(area);

            Series series = new Series("seriesMileage_KKA");

            series.ChartArea = area.Name;
            series.ChartType = SeriesChartType.Column;
            series.XValueType = ChartValueType.Int32;
            series.IsXValueIndexed = true;
            series.IsValueShownAsLabel = true;
            series.LabelFormat = "0.##";
            series.Color = Color.SteelBlue;

            chartMileage_KKA.Series.Add(series);

            panelChart_KKA.Controls.Add(chartMileage_KKA);
        }
        private void ShowChart(List<string[]> data)
        {
            Series series = chartMileage_KKA.Series[0];

            series.Points.Clear();

            int x = 1;

            foreach (var pair in ds.GetMileage(data))
            {
                int index = series.Points.AddXY(x, (double)pair.Value);

                series.Points[index].AxisLabel = pair.Key;

                x++;
            }
        }
        private void ShowTrips(List<string[]> data)
        {
            dataGridViewTrips_KKA.Rows.Clear();

            foreach (string[] row in data)
            {
                int index = dataGridViewTrips_KKA.Rows.Add(row);

                dataGridViewTrips_KKA.Rows[index].Tag = row;
            }

            statusCount_KKA.Text = "Рейсов: " + data.Count;

            ShowStatistics(data);

            ShowChart(data);
        }
        private void menuAbout_KKA_Click(object? sender, EventArgs e)
        {
            using (FormAbout formAbout_KKA = new FormAbout())
            {
                formAbout_KKA.ShowDialog();
            }
        }
        private void buttonGuide_KKA_Click(object? sender, EventArgs e)
        {
            using (FormGuide formGuide_KKA = new FormGuide())
            {
                formGuide_KKA.ShowDialog();
            }
        }
        private void menuExit_KKA_Click(object? sender, EventArgs e)
        {
            Close();
        }
        private bool SaveFile(bool saveAs)
        {
            try
            {
                string path = openFilePath;

                if (saveAs || string.IsNullOrEmpty(path))
                {
                    if (saveFileDialogTask_KKA.ShowDialog() != DialogResult.OK)
                    {
                        return false;
                    }

                    path = saveFileDialogTask_KKA.FileName;
                }

                ds.SaveToFile(path, trips);

                openFilePath = path;

                statusFile_KKA.Text = openFilePath;

                isChanged = false;

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Ошибка сохранения файла",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }
        private void menuSaveAs_KKA_Click(object? sender, EventArgs e)
        {
            if (SaveFile(true))
            {
                MessageBox.Show("Файл успешно сохранён",
                    "Сохранение файла",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        private bool ConfirmChanges()
        {
            if (!isChanged)
            {
                return true;
            }

            DialogResult result = MessageBox.Show(
                "Сохранить изменения в файле?",
                "Подтверждение",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                return SaveFile(false);
            }

            if (result == DialogResult.No)
            {
                return true;
            }

            return false;
        }
        private void menuNew_KKA_Click(object? sender, EventArgs e)
        {
            if (!ConfirmChanges())
            {
                return;
            }

            trips.Clear();

            openFilePath = "";

            isChanged = false;

            sortColumn = -1;

            ascending = true;

            foreach (DataGridViewColumn column in dataGridViewTrips_KKA.Columns)
            {
                column.HeaderCell.SortGlyphDirection = SortOrder.None;
            }

            textBoxSearch_KKA.Clear();

            LoadDestinations();

            ApplyFilters();

            statusFile_KKA.Text = "Новый журнал";
        }
        private void FormMain_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!ConfirmChanges())
            {
                e.Cancel = true;
            }
        }
        private void SetToolTips()
        {
            toolTipInfo_KKA.ToolTipIcon = ToolTipIcon.Info;
            toolTipInfo_KKA.IsBalloon = true;
            toolTipInfo_KKA.InitialDelay = 500;
            toolTipInfo_KKA.AutoPopDelay = 5000;
            toolTipInfo_KKA.ReshowDelay = 100;

            toolStripTrips_KKA.ShowItemToolTips = true;

            buttonOpen_KKA.ToolTipText = "Открыть файл CSV (Ctrl+O)";

            buttonSave_KKA.ToolTipText = "Сохранить данные (Ctrl+S)";

            buttonAdd_KKA.ToolTipText = "Добавить новый рейс (Insert)";

            buttonEdit_KKA.ToolTipText = "Изменить выбранный рейс (F2)";

            buttonDelete_KKA.ToolTipText = "Удалить выбранный рейс (Ctrl+D)";

            buttonGuide_KKA.ToolTipText = "Руководство пользователя (F1)";

            toolTipInfo_KKA.SetToolTip(textBoxSearch_KKA,
                "Введите данные для поиска рейса");

            toolTipInfo_KKA.SetToolTip(comboBoxDestination_KKA,
                "Выберите пункт назначения");

            toolTipInfo_KKA.SetToolTip(buttonReset_KKA,
                "Сбросить поиск и фильтрацию");

            toolTipInfo_KKA.SetToolTip(dataGridViewTrips_KKA,
                "Двойное нажатие на строку для редактирования рейса");

            toolTipInfo_KKA.SetToolTip(labelStats_KKA,
                "Статистика пробега отображаемых рейсов");

            toolTipInfo_KKA.SetToolTip(chartMileage_KKA,
                "Пять направлений с наибольшим суммарным пробегом");
        }
        private void SetHotKeys()
        {
            menuNew_KKA.ShortcutKeys = Keys.Control | Keys.N;

            menuOpen_KKA.ShortcutKeys = Keys.Control | Keys.O;

            menuSave_KKA.ShortcutKeys = Keys.Control | Keys.S;

            menuSaveAs_KKA.ShortcutKeys =
                Keys.Control | Keys.Shift | Keys.S;

            menuAdd_KKA.ShortcutKeys = Keys.Insert;

            menuEdit_KKA.ShortcutKeys = Keys.F2;

            menuDelete_KKA.ShortcutKeys = Keys.Control | Keys.D;

            menuGuide_KKA.ShortcutKeys = Keys.F1;
        }
    }

}