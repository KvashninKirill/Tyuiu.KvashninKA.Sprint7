namespace Tyuiu.KvashninKA.Sprint7.Project.V8
{
    partial class FormAbout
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout));
            labelAbout_KKA = new Label();
            buttonClose_KKA = new Button();
            SuspendLayout();
            // 
            // labelAbout_KKA
            // 
            labelAbout_KKA.Font = new Font("Segoe UI", 10F);
            labelAbout_KKA.Location = new Point(20, 20);
            labelAbout_KKA.Name = "labelAbout_KKA";
            labelAbout_KKA.Size = new Size(460, 210);
            labelAbout_KKA.TabIndex = 1;
            labelAbout_KKA.Text = resources.GetString("labelAbout_KKA.Text");
            // 
            // buttonClose_KKA
            // 
            buttonClose_KKA.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonClose_KKA.DialogResult = DialogResult.OK;
            buttonClose_KKA.Location = new Point(384, 250);
            buttonClose_KKA.Name = "buttonClose_KKA";
            buttonClose_KKA.Size = new Size(110, 32);
            buttonClose_KKA.TabIndex = 2;
            buttonClose_KKA.Text = "ОК";
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(504, 301);
            Controls.Add(buttonClose_KKA);
            Controls.Add(labelAbout_KKA);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "О программе";
            ResumeLayout(false);
        }

        #endregion

        private Label labelAbout_KKA;
        private Button buttonClose_KKA;
    }
}