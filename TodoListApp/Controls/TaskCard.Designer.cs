namespace TodoListApp.Controls
{
    partial class TaskCard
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
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            chkCompleted = new CheckBox();
            lblTitle = new Label();
            lblDescription = new Label();
            lblDueDate = new Label();
            btnEdit = new Button();
            btnDelete = new Button();
            SuspendLayout();
            // 
            // chkCompleted
            // 
            chkCompleted.AutoSize = true;
            chkCompleted.Location = new Point(3, 8);
            chkCompleted.Name = "chkCompleted";
            chkCompleted.Size = new Size(43, 24);
            chkCompleted.TabIndex = 0;
            chkCompleted.Text = "\"\"";
            chkCompleted.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ImageAlign = ContentAlignment.TopCenter;
            lblTitle.Location = new Point(52, 8);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(63, 25);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "label1";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.ForeColor = Color.Gray;
            lblDescription.Location = new Point(52, 33);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(50, 20);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "label1";
            // 
            // lblDueDate
            // 
            lblDueDate.AutoSize = true;
            lblDueDate.Font = new Font("Segoe UI", 8.5F);
            lblDueDate.ForeColor = SystemColors.HotTrack;
            lblDueDate.Location = new Point(52, 56);
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Size = new Size(50, 20);
            lblDueDate.TabIndex = 3;
            lblDueDate.Text = "label1";
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(265, 24);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 29);
            btnEdit.TabIndex = 4;
            btnEdit.Text = "Изменить";
            btnEdit.TextAlign = ContentAlignment.MiddleRight;
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(365, 24);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // TaskCard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(lblDueDate);
            Controls.Add(lblDescription);
            Controls.Add(lblTitle);
            Controls.Add(chkCompleted);
            Name = "TaskCard";
            Size = new Size(558, 83);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkCompleted;
        private Label lblTitle;
        private Label lblDescription;
        private Label lblDueDate;
        private Button btnEdit;
        private Button btnDelete;
    }
}
