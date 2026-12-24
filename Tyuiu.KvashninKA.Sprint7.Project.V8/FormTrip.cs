using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tyuiu.KvashninKA.Sprint7.Project.V8.Lib;
using System.Globalization;

namespace Tyuiu.KvashninKA.Sprint7.Project.V8
{
    public partial class FormTrip : Form
    {
        DataService ds = new DataService();

        public string[] Row = new string[10];

        public FormTrip()
        {
            InitializeComponent();
        }
        private void buttonConfirm_KKA_Click(object? sender, EventArgs e)
        {
            Row[0] = dateTimePickerDeparture_KKA.Value.ToString("dd.MM.yyyy");

            Row[1] = dateTimePickerArrival_KKA.Value.ToString("dd.MM.yyyy");

            Row[2] = textBoxPlate_KKA.Text.Trim();

            Row[3] = textBoxModel_KKA.Text.Trim();

            Row[4] = textBoxDriver_KKA.Text.Trim();

            Row[5] = textBoxOrigin_KKA.Text.Trim();

            Row[6] = textBoxDestination_KKA.Text.Trim();

            Row[7] = numericUpDownDistance_KKA.Value.ToString(
                "0.##", CultureInfo.GetCultureInfo("ru-RU"));

            Row[8] = numericUpDownCargo_KKA.Value.ToString(
                "0.##", CultureInfo.GetCultureInfo("ru-RU"));

            Row[9] = numericUpDownFuel_KKA.Value.ToString(
                "0.##", CultureInfo.GetCultureInfo("ru-RU"));

            if (!ds.CheckRow(Row))
            {
                MessageBox.Show(
                    "Проверьте заполнение полей, даты и пробег.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult = DialogResult.OK;
        }
        public void LoadTrip(string[] row)
        {
            Text = "Редактирование рейса";

            dateTimePickerDeparture_KKA.Value =
                DateTime.ParseExact(row[0], "dd.MM.yyyy",
                CultureInfo.InvariantCulture);

            dateTimePickerArrival_KKA.Value =
                DateTime.ParseExact(row[1], "dd.MM.yyyy",
                CultureInfo.InvariantCulture);

            textBoxPlate_KKA.Text = row[2];

            textBoxModel_KKA.Text = row[3];

            textBoxDriver_KKA.Text = row[4];

            textBoxOrigin_KKA.Text = row[5];

            textBoxDestination_KKA.Text = row[6];

            numericUpDownDistance_KKA.Value =
                decimal.Parse(row[7].Replace(',', '.'),
                CultureInfo.InvariantCulture);

            numericUpDownCargo_KKA.Value =
                decimal.Parse(row[8].Replace(',', '.'),
                CultureInfo.InvariantCulture);

            numericUpDownFuel_KKA.Value =
                decimal.Parse(row[9].Replace(',', '.'),
                CultureInfo.InvariantCulture);
        }
    }
}
