namespace Tyuiu.ChekaevLA.Sprint6.Task0.V10
{
    partial class FormMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            this.photocondition_CLA = new System.Windows.Forms.PictureBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.FAQ_CLA = new System.Windows.Forms.Button();
            this.dataout_CLA = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.photocondition_CLA)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // photocondition_CLA
            // 
            this.photocondition_CLA.Image = ((System.Drawing.Image)(resources.GetObject("photocondition_CLA.Image")));
            this.photocondition_CLA.Location = new System.Drawing.Point(17, 30);
            this.photocondition_CLA.Name = "photocondition_CLA";
            this.photocondition_CLA.Size = new System.Drawing.Size(1019, 278);
            this.photocondition_CLA.TabIndex = 1;
            this.photocondition_CLA.TabStop = false;
            this.photocondition_CLA.Click += new System.EventHandler(this.photocondition_CLA_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.photocondition_CLA);
            this.groupBox1.Location = new System.Drawing.Point(17, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1059, 308);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Условие";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.FAQ_CLA);
            this.groupBox2.Controls.Add(this.dataout_CLA);
            this.groupBox2.Location = new System.Drawing.Point(17, 326);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1059, 198);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Вывод данных";
            // 
            // FAQ_CLA
            // 
            this.FAQ_CLA.Location = new System.Drawing.Point(797, 151);
            this.FAQ_CLA.Name = "FAQ_CLA";
            this.FAQ_CLA.Size = new System.Drawing.Size(39, 38);
            this.FAQ_CLA.TabIndex = 5;
            this.FAQ_CLA.Text = "?";
            this.FAQ_CLA.UseVisualStyleBackColor = true;
            this.FAQ_CLA.MouseClick += new System.Windows.Forms.MouseEventHandler(this.FAQ_CLA_MouseClick);
            // 
            // dataout_CLA
            // 
            this.dataout_CLA.Location = new System.Drawing.Point(17, 42);
            this.dataout_CLA.Name = "dataout_CLA";
            this.dataout_CLA.Size = new System.Drawing.Size(100, 31);
            this.dataout_CLA.TabIndex = 0;
            this.dataout_CLA.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1088, 527);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "FormMain";
            this.Text = "Спринт 6 | Таск 0 | Вариант 10 | Чекаев Л. А.";
            this.Load += new System.EventHandler(this.FormMain_Load);
            ((System.ComponentModel.ISupportInitialize)(this.photocondition_CLA)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.PictureBox photocondition_CLA;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox dataout_CLA;
        private System.Windows.Forms.Button FAQ_CLA;
    }
}

