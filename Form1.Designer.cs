namespace PhotoPrint
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.radio912 = new System.Windows.Forms.RadioButton();
            this.radio1215 = new System.Windows.Forms.RadioButton();
            this.radio1824 = new System.Windows.Forms.RadioButton();

            this.labelSize = new System.Windows.Forms.Label();
            this.labelCount = new System.Windows.Forms.Label();

            this.numCount = new System.Windows.Forms.NumericUpDown();
            this.buttonCalc = new System.Windows.Forms.Button();
            this.textResult = new System.Windows.Forms.TextBox();

            ((System.ComponentModel.ISupportInitialize)(this.numCount)).BeginInit();
            this.SuspendLayout();

            // === Label Size ===
            this.labelSize.Text = "Оберіть розмір фото:";
            this.labelSize.Location = new System.Drawing.Point(30, 20);

            // === RadioButtons ===
            this.radio912.Text = "9 x 12 — 5 грн";
            this.radio912.Location = new System.Drawing.Point(30, 50);

            this.radio1215.Text = "12 x 15 — 8 грн";
            this.radio1215.Location = new System.Drawing.Point(30, 80);

            this.radio1824.Text = "18 x 24 — 15 грн";
            this.radio1824.Location = new System.Drawing.Point(30, 110);

            // === Label Count ===
            this.labelCount.Text = "Кількість фотографій:";
            this.labelCount.Location = new System.Drawing.Point(30, 150);

            // === NumericUpDown ===
            this.numCount.Location = new System.Drawing.Point(200, 150);
            this.numCount.Minimum = 1;
            this.numCount.Maximum = 500;

            // === Button ===
            this.buttonCalc.Text = "Розрахувати";
            this.buttonCalc.Location = new System.Drawing.Point(30, 190);
            this.buttonCalc.Click += new System.EventHandler(this.buttonCalc_Click);

            // === Output ===
            this.textResult.Location = new System.Drawing.Point(30, 230);
            this.textResult.Multiline = true;
            this.textResult.Size = new System.Drawing.Size(250, 120);

            // === Form ===
            this.ClientSize = new System.Drawing.Size(330, 380);
            this.Controls.Add(this.radio912);
            this.Controls.Add(this.radio1215);
            this.Controls.Add(this.radio1824);
            this.Controls.Add(this.labelSize);
            this.Controls.Add(this.labelCount);
            this.Controls.Add(this.numCount);
            this.Controls.Add(this.buttonCalc);
            this.Controls.Add(this.textResult);

            this.Text = "Розрахунок друку фото";

            ((System.ComponentModel.ISupportInitialize)(this.numCount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.RadioButton radio912;
        private System.Windows.Forms.RadioButton radio1215;
        private System.Windows.Forms.RadioButton radio1824;

        private System.Windows.Forms.Label labelSize;
        private System.Windows.Forms.Label labelCount;

        private System.Windows.Forms.NumericUpDown numCount;
        private System.Windows.Forms.Button buttonCalc;
        private System.Windows.Forms.TextBox textResult;
    }
}