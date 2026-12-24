namespace Tyuiu.KvashninKA.Sprint7.Project.V8
{
    partial class FormTrip
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            labelDeparture_KKA = new Label();
            dateTimePickerDeparture_KKA = new DateTimePicker();
            labelArrival_KKA = new Label();
            dateTimePickerArrival_KKA = new DateTimePicker();
            labelPlate_KKA = new Label();
            textBoxPlate_KKA = new TextBox();
            labelModel_KKA = new Label();
            textBoxModel_KKA = new TextBox();
            labelDriver_KKA = new Label();
            textBoxDriver_KKA = new TextBox();
            labelOrigin_KKA = new Label();
            textBoxOrigin_KKA = new TextBox();
            labelDestination_KKA = new Label();
            textBoxDestination_KKA = new TextBox();
            labelDistance_KKA = new Label();
            numericUpDownDistance_KKA = new NumericUpDown();
            labelCargo_KKA = new Label();
            numericUpDownCargo_KKA = new NumericUpDown();
            labelFuel_KKA = new Label();
            numericUpDownFuel_KKA = new NumericUpDown();
            buttonConfirm_KKA = new Button();
            toolTipInfo_KKA = new ToolTip(components);
            buttonCancel_KKA = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownDistance_KKA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCargo_KKA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownFuel_KKA).BeginInit();
            SuspendLayout();
            // 
            // labelDeparture_KKA
            // 
            labelDeparture_KKA.Location = new Point(24, 24);
            labelDeparture_KKA.Name = "labelDeparture_KKA";
            labelDeparture_KKA.Size = new Size(145, 24);
            labelDeparture_KKA.TabIndex = 12;
            labelDeparture_KKA.Text = "Дата выезда";
            // 
            // dateTimePickerDeparture_KKA
            // 
            dateTimePickerDeparture_KKA.Format = DateTimePickerFormat.Short;
            dateTimePickerDeparture_KKA.Location = new Point(178, 21);
            dateTimePickerDeparture_KKA.MaxDate = new DateTime(2100, 12, 31, 0, 0, 0, 0);
            dateTimePickerDeparture_KKA.MinDate = new DateTime(1900, 1, 1, 0, 0, 0, 0);
            dateTimePickerDeparture_KKA.Name = "dateTimePickerDeparture_KKA";
            dateTimePickerDeparture_KKA.Size = new Size(282, 23);
            dateTimePickerDeparture_KKA.TabIndex = 13;
            toolTipInfo_KKA.SetToolTip(dateTimePickerDeparture_KKA, "Дата выезда");
            // 
            // labelArrival_KKA
            // 
            labelArrival_KKA.Location = new Point(24, 63);
            labelArrival_KKA.Name = "labelArrival_KKA";
            labelArrival_KKA.Size = new Size(145, 24);
            labelArrival_KKA.TabIndex = 14;
            labelArrival_KKA.Text = "Дата прибытия";
            // 
            // dateTimePickerArrival_KKA
            // 
            dateTimePickerArrival_KKA.Format = DateTimePickerFormat.Short;
            dateTimePickerArrival_KKA.Location = new Point(178, 60);
            dateTimePickerArrival_KKA.MaxDate = new DateTime(2100, 12, 31, 0, 0, 0, 0);
            dateTimePickerArrival_KKA.MinDate = new DateTime(1900, 1, 1, 0, 0, 0, 0);
            dateTimePickerArrival_KKA.Name = "dateTimePickerArrival_KKA";
            dateTimePickerArrival_KKA.Size = new Size(282, 23);
            dateTimePickerArrival_KKA.TabIndex = 15;
            toolTipInfo_KKA.SetToolTip(dateTimePickerArrival_KKA, "Дата прибытия");
            // 
            // labelPlate_KKA
            // 
            labelPlate_KKA.Location = new Point(24, 102);
            labelPlate_KKA.Name = "labelPlate_KKA";
            labelPlate_KKA.Size = new Size(145, 24);
            labelPlate_KKA.TabIndex = 16;
            labelPlate_KKA.Text = "Госномер";
            // 
            // textBoxPlate_KKA
            // 
            textBoxPlate_KKA.Location = new Point(178, 99);
            textBoxPlate_KKA.MaxLength = 100;
            textBoxPlate_KKA.Name = "textBoxPlate_KKA";
            textBoxPlate_KKA.Size = new Size(282, 23);
            textBoxPlate_KKA.TabIndex = 17;
            toolTipInfo_KKA.SetToolTip(textBoxPlate_KKA, "Госномер (обязательно)");
            // 
            // labelModel_KKA
            // 
            labelModel_KKA.Location = new Point(24, 141);
            labelModel_KKA.Name = "labelModel_KKA";
            labelModel_KKA.Size = new Size(145, 24);
            labelModel_KKA.TabIndex = 18;
            labelModel_KKA.Text = "Марка автомобиля";
            // 
            // textBoxModel_KKA
            // 
            textBoxModel_KKA.Location = new Point(178, 138);
            textBoxModel_KKA.MaxLength = 100;
            textBoxModel_KKA.Name = "textBoxModel_KKA";
            textBoxModel_KKA.Size = new Size(282, 23);
            textBoxModel_KKA.TabIndex = 19;
            toolTipInfo_KKA.SetToolTip(textBoxModel_KKA, "Марка автомобиля (обязательно)");
            // 
            // labelDriver_KKA
            // 
            labelDriver_KKA.Location = new Point(24, 180);
            labelDriver_KKA.Name = "labelDriver_KKA";
            labelDriver_KKA.Size = new Size(145, 24);
            labelDriver_KKA.TabIndex = 20;
            labelDriver_KKA.Text = "Водитель, ФИО";
            // 
            // textBoxDriver_KKA
            // 
            textBoxDriver_KKA.Location = new Point(178, 177);
            textBoxDriver_KKA.MaxLength = 100;
            textBoxDriver_KKA.Name = "textBoxDriver_KKA";
            textBoxDriver_KKA.Size = new Size(282, 23);
            textBoxDriver_KKA.TabIndex = 21;
            toolTipInfo_KKA.SetToolTip(textBoxDriver_KKA, "Водитель, ФИО (обязательно)");
            // 
            // labelOrigin_KKA
            // 
            labelOrigin_KKA.Location = new Point(24, 219);
            labelOrigin_KKA.Name = "labelOrigin_KKA";
            labelOrigin_KKA.Size = new Size(145, 24);
            labelOrigin_KKA.TabIndex = 23;
            labelOrigin_KKA.Text = "Откуда";
            // 
            // textBoxOrigin_KKA
            // 
            textBoxOrigin_KKA.Location = new Point(178, 216);
            textBoxOrigin_KKA.MaxLength = 100;
            textBoxOrigin_KKA.Name = "textBoxOrigin_KKA";
            textBoxOrigin_KKA.Size = new Size(282, 23);
            textBoxOrigin_KKA.TabIndex = 22;
            toolTipInfo_KKA.SetToolTip(textBoxOrigin_KKA, "Откуда (обязательно)");
            // 
            // labelDestination_KKA
            // 
            labelDestination_KKA.Location = new Point(24, 258);
            labelDestination_KKA.Name = "labelDestination_KKA";
            labelDestination_KKA.Size = new Size(145, 24);
            labelDestination_KKA.TabIndex = 24;
            labelDestination_KKA.Text = "Куда";
            // 
            // textBoxDestination_KKA
            // 
            textBoxDestination_KKA.Location = new Point(178, 255);
            textBoxDestination_KKA.MaxLength = 100;
            textBoxDestination_KKA.Name = "textBoxDestination_KKA";
            textBoxDestination_KKA.Size = new Size(282, 23);
            textBoxDestination_KKA.TabIndex = 25;
            toolTipInfo_KKA.SetToolTip(textBoxDestination_KKA, "Куда (обязательно)");
            // 
            // labelDistance_KKA
            // 
            labelDistance_KKA.Location = new Point(24, 297);
            labelDistance_KKA.Name = "labelDistance_KKA";
            labelDistance_KKA.Size = new Size(145, 24);
            labelDistance_KKA.TabIndex = 26;
            labelDistance_KKA.Text = "Пробег, км";
            // 
            // numericUpDownDistance_KKA
            // 
            numericUpDownDistance_KKA.DecimalPlaces = 2;
            numericUpDownDistance_KKA.Location = new Point(178, 294);
            numericUpDownDistance_KKA.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            numericUpDownDistance_KKA.Name = "numericUpDownDistance_KKA";
            numericUpDownDistance_KKA.Size = new Size(282, 23);
            numericUpDownDistance_KKA.TabIndex = 27;
            toolTipInfo_KKA.SetToolTip(numericUpDownDistance_KKA, "Пробег, км");
            // 
            // labelCargo_KKA
            // 
            labelCargo_KKA.Location = new Point(24, 336);
            labelCargo_KKA.Name = "labelCargo_KKA";
            labelCargo_KKA.Size = new Size(145, 24);
            labelCargo_KKA.TabIndex = 28;
            labelCargo_KKA.Text = "Масса груза, т";
            // 
            // numericUpDownCargo_KKA
            // 
            numericUpDownCargo_KKA.DecimalPlaces = 2;
            numericUpDownCargo_KKA.Location = new Point(178, 333);
            numericUpDownCargo_KKA.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            numericUpDownCargo_KKA.Name = "numericUpDownCargo_KKA";
            numericUpDownCargo_KKA.Size = new Size(282, 23);
            numericUpDownCargo_KKA.TabIndex = 29;
            toolTipInfo_KKA.SetToolTip(numericUpDownCargo_KKA, "Масса груза, т");
            // 
            // labelFuel_KKA
            // 
            labelFuel_KKA.Location = new Point(24, 375);
            labelFuel_KKA.Name = "labelFuel_KKA";
            labelFuel_KKA.Size = new Size(145, 24);
            labelFuel_KKA.TabIndex = 30;
            labelFuel_KKA.Text = "Топливо, л";
            // 
            // numericUpDownFuel_KKA
            // 
            numericUpDownFuel_KKA.DecimalPlaces = 2;
            numericUpDownFuel_KKA.Location = new Point(178, 372);
            numericUpDownFuel_KKA.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            numericUpDownFuel_KKA.Name = "numericUpDownFuel_KKA";
            numericUpDownFuel_KKA.Size = new Size(282, 23);
            numericUpDownFuel_KKA.TabIndex = 31;
            toolTipInfo_KKA.SetToolTip(numericUpDownFuel_KKA, "Топливо, л");
            // 
            // buttonConfirm_KKA
            // 
            buttonConfirm_KKA.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonConfirm_KKA.Location = new Point(224, 416);
            buttonConfirm_KKA.Name = "buttonConfirm_KKA";
            buttonConfirm_KKA.Size = new Size(114, 34);
            buttonConfirm_KKA.TabIndex = 32;
            buttonConfirm_KKA.Text = "Применить";
            toolTipInfo_KKA.SetToolTip(buttonConfirm_KKA, "Проверить данные и внести запись");
            buttonConfirm_KKA.Click += buttonConfirm_KKA_Click;
            // 
            // buttonCancel_KKA
            // 
            buttonCancel_KKA.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCancel_KKA.DialogResult = DialogResult.Cancel;
            buttonCancel_KKA.Location = new Point(346, 416);
            buttonCancel_KKA.Name = "buttonCancel_KKA";
            buttonCancel_KKA.Size = new Size(114, 34);
            buttonCancel_KKA.TabIndex = 33;
            buttonCancel_KKA.Text = "Отмена";
            toolTipInfo_KKA.SetToolTip(buttonCancel_KKA, "Закрыть без изменений");
            // 
            // FormTrip
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 471);
            Controls.Add(labelDeparture_KKA);
            Controls.Add(dateTimePickerDeparture_KKA);
            Controls.Add(labelArrival_KKA);
            Controls.Add(dateTimePickerArrival_KKA);
            Controls.Add(labelPlate_KKA);
            Controls.Add(textBoxPlate_KKA);
            Controls.Add(labelModel_KKA);
            Controls.Add(textBoxModel_KKA);
            Controls.Add(labelDriver_KKA);
            Controls.Add(textBoxDriver_KKA);
            Controls.Add(labelOrigin_KKA);
            Controls.Add(textBoxOrigin_KKA);
            Controls.Add(labelDestination_KKA);
            Controls.Add(textBoxDestination_KKA);
            Controls.Add(labelDistance_KKA);
            Controls.Add(numericUpDownDistance_KKA);
            Controls.Add(labelCargo_KKA);
            Controls.Add(numericUpDownCargo_KKA);
            Controls.Add(labelFuel_KKA);
            Controls.Add(numericUpDownFuel_KKA);
            Controls.Add(buttonConfirm_KKA);
            Controls.Add(buttonCancel_KKA);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormTrip";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Добавить рейс";
            ((System.ComponentModel.ISupportInitialize)numericUpDownDistance_KKA).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCargo_KKA).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownFuel_KKA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelDeparture_KKA;
        private DateTimePicker dateTimePickerDeparture_KKA;
        private ToolTip toolTipInfo_KKA;
        private Label labelArrival_KKA;
        private DateTimePicker dateTimePickerArrival_KKA;
        private Label labelPlate_KKA;
        private TextBox textBoxPlate_KKA;
        private Label labelModel_KKA;
        private TextBox textBoxModel_KKA;
        private Label labelDriver_KKA;
        private TextBox textBoxDriver_KKA;
        private Label labelOrigin_KKA;
        private TextBox textBoxOrigin_KKA;
        private Label labelDestination_KKA;
        private TextBox textBoxDestination_KKA;
        private Label labelDistance_KKA;
        private NumericUpDown numericUpDownDistance_KKA;
        private Label labelCargo_KKA;
        private NumericUpDown numericUpDownCargo_KKA;
        private Label labelFuel_KKA;
        private NumericUpDown numericUpDownFuel_KKA;
        private Button buttonConfirm_KKA;
        private Button buttonCancel_KKA;
    }
}