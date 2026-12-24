namespace Tyuiu.KvashninKA.Sprint7.Project.V8
{
    partial class FormGuide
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormGuide));
            labelGuide_KKA = new Label();
            buttonClose_KKA = new Button();
            SuspendLayout();
            // 
            // labelGuide_KKA
            // 
            labelGuide_KKA.Font = new Font("Segoe UI", 10F);
            labelGuide_KKA.Location = new Point(22, 20);
            labelGuide_KKA.Name = "labelGuide_KKA";
            labelGuide_KKA.Size = new Size(535, 298);
            labelGuide_KKA.TabIndex = 1;
            labelGuide_KKA.Text = resources.GetString("labelGuide_KKA.Text");
            // 
            // buttonClose_KKA
            // 
            buttonClose_KKA.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonClose_KKA.BackColor = SystemColors.Control;
            buttonClose_KKA.DialogResult = DialogResult.OK;
            buttonClose_KKA.Location = new Point(445, 326);
            buttonClose_KKA.Name = "buttonClose_KKA";
            buttonClose_KKA.Size = new Size(110, 32);
            buttonClose_KKA.TabIndex = 2;
            buttonClose_KKA.Text = "ОК";
            buttonClose_KKA.UseVisualStyleBackColor = false;
            // 
            // FormGuide
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 381);
            Controls.Add(buttonClose_KKA);
            Controls.Add(labelGuide_KKA);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormGuide";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Руководство пользователя";
            ResumeLayout(false);
        }

        #endregion

        private Label labelGuide_KKA;
        private Button buttonClose_KKA;
    }
}