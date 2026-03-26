namespace SchoolMagazine
{
    partial class StudentAddForm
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
            txtFullName = new TextBox();
            chkExpelled = new CheckBox();
            cmbGender = new ComboBox();
            chkHasDebt = new CheckBox();
            save = new Button();
            cancel = new Button();
            dtpDateBirth = new DateTimePicker();
            nudAverageGrade = new NumericUpDown();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudAverageGrade).BeginInit();
            SuspendLayout();
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(20, 37);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(329, 23);
            txtFullName.TabIndex = 0;
            // 
            // chkExpelled
            // 
            chkExpelled.AutoSize = true;
            chkExpelled.Location = new Point(20, 247);
            chkExpelled.Name = "chkExpelled";
            chkExpelled.Size = new Size(80, 19);
            chkExpelled.TabIndex = 1;
            chkExpelled.Text = "Отчислен";
            chkExpelled.UseVisualStyleBackColor = true;
            // 
            // cmbGender
            // 
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Мужской", "Женский" });
            cmbGender.Location = new Point(20, 89);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(121, 23);
            cmbGender.TabIndex = 2;
            // 
            // chkHasDebt
            // 
            chkHasDebt.AutoSize = true;
            chkHasDebt.Location = new Point(20, 272);
            chkHasDebt.Name = "chkHasDebt";
            chkHasDebt.Size = new Size(99, 19);
            chkHasDebt.TabIndex = 3;
            chkHasDebt.Text = "Задолжность";
            chkHasDebt.UseVisualStyleBackColor = true;
            // 
            // save
            // 
            save.Location = new Point(15, 323);
            save.Name = "save";
            save.Size = new Size(122, 23);
            save.TabIndex = 4;
            save.Text = "Сохранить";
            save.UseVisualStyleBackColor = true;
            save.Click += save_Click;
            // 
            // cancel
            // 
            cancel.Location = new Point(152, 323);
            cancel.Name = "cancel";
            cancel.Size = new Size(122, 23);
            cancel.TabIndex = 5;
            cancel.Text = "Отмена";
            cancel.UseVisualStyleBackColor = true;
            cancel.Click += cancel_Click;
            // 
            // dtpDateBirth
            // 
            dtpDateBirth.Location = new Point(20, 150);
            dtpDateBirth.Name = "dtpDateBirth";
            dtpDateBirth.Size = new Size(120, 23);
            dtpDateBirth.TabIndex = 6;
            // 
            // nudAverageGrade
            // 
            nudAverageGrade.DecimalPlaces = 2;
            nudAverageGrade.Location = new Point(20, 209);
            nudAverageGrade.Name = "nudAverageGrade";
            nudAverageGrade.Size = new Size(120, 23);
            nudAverageGrade.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 9);
            label1.Name = "label1";
            label1.Size = new Size(37, 15);
            label1.TabIndex = 8;
            label1.Text = "ФИО:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 71);
            label2.Name = "label2";
            label2.Size = new Size(33, 15);
            label2.TabIndex = 9;
            label2.Text = "Пол:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 132);
            label3.Name = "label3";
            label3.Size = new Size(93, 15);
            label3.TabIndex = 10;
            label3.Text = "Дата рождения:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 191);
            label4.Name = "label4";
            label4.Size = new Size(88, 15);
            label4.TabIndex = 11;
            label4.Text = "Срдений балл:";
            // 
            // StudentAddForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(430, 414);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(nudAverageGrade);
            Controls.Add(dtpDateBirth);
            Controls.Add(cancel);
            Controls.Add(save);
            Controls.Add(chkHasDebt);
            Controls.Add(cmbGender);
            Controls.Add(chkExpelled);
            Controls.Add(txtFullName);
            Name = "StudentAddForm";
            Text = "Добавление студента";
            ((System.ComponentModel.ISupportInitialize)nudAverageGrade).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFullName;
        private CheckBox chkExpelled;
        private ComboBox cmbGender;
        private CheckBox chkHasDebt;
        private Button save;
        private Button cancel;
        private DateTimePicker dtpDateBirth;
        private NumericUpDown nudAverageGrade;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}
