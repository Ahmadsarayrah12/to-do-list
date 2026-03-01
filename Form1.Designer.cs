namespace to_do_list
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.txtTask = new System.Windows.Forms.TextBox();
            this.btnAddTask = new System.Windows.Forms.Button();
            this.chkBoxTasks = new System.Windows.Forms.CheckedListBox();
            this.btnDeleteTask = new System.Windows.Forms.Button();
            this.btnClearTasks = new System.Windows.Forms.Button();
            this.btnClearCompleted = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtTask
            // 
            this.txtTask.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTask.Location = new System.Drawing.Point(170, 176);
            this.txtTask.MaxLength = 45;
            this.txtTask.Name = "txtTask";
            this.txtTask.Size = new System.Drawing.Size(381, 30);
            this.txtTask.TabIndex = 0;
            // 
            // btnAddTask
            // 
            this.btnAddTask.BackColor = System.Drawing.Color.DarkGreen;
            this.btnAddTask.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddTask.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAddTask.Location = new System.Drawing.Point(557, 176);
            this.btnAddTask.Name = "btnAddTask";
            this.btnAddTask.Size = new System.Drawing.Size(75, 30);
            this.btnAddTask.TabIndex = 1;
            this.btnAddTask.Text = "➕";
            this.btnAddTask.UseVisualStyleBackColor = false;
            this.btnAddTask.Click += new System.EventHandler(this.btnAddTask_Click);
            // 
            // chkBoxTasks
            // 
            this.chkBoxTasks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(11)))), ((int)(((byte)(20)))));
            this.chkBoxTasks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.chkBoxTasks.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkBoxTasks.ForeColor = System.Drawing.SystemColors.Menu;
            this.chkBoxTasks.FormattingEnabled = true;
            this.chkBoxTasks.Location = new System.Drawing.Point(170, 222);
            this.chkBoxTasks.Name = "chkBoxTasks";
            this.chkBoxTasks.Size = new System.Drawing.Size(462, 405);
            this.chkBoxTasks.TabIndex = 2;
            // 
            // btnDeleteTask
            // 
            this.btnDeleteTask.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnDeleteTask.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteTask.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnDeleteTask.Location = new System.Drawing.Point(466, 633);
            this.btnDeleteTask.Name = "btnDeleteTask";
            this.btnDeleteTask.Size = new System.Drawing.Size(85, 47);
            this.btnDeleteTask.TabIndex = 3;
            this.btnDeleteTask.Text = "Delete Task";
            this.btnDeleteTask.UseVisualStyleBackColor = false;
            this.btnDeleteTask.Click += new System.EventHandler(this.btnDeleteTask_Click);
            // 
            // btnClearTasks
            // 
            this.btnClearTasks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnClearTasks.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearTasks.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnClearTasks.Location = new System.Drawing.Point(557, 633);
            this.btnClearTasks.Name = "btnClearTasks";
            this.btnClearTasks.Size = new System.Drawing.Size(75, 47);
            this.btnClearTasks.TabIndex = 4;
            this.btnClearTasks.Text = "Clear All";
            this.btnClearTasks.UseVisualStyleBackColor = false;
            this.btnClearTasks.Click += new System.EventHandler(this.btnClearTasks_Click);
            // 
            // btnClearCompleted
            // 
            this.btnClearCompleted.BackColor = System.Drawing.Color.CornflowerBlue;
            this.btnClearCompleted.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearCompleted.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnClearCompleted.Location = new System.Drawing.Point(170, 633);
            this.btnClearCompleted.Name = "btnClearCompleted";
            this.btnClearCompleted.Size = new System.Drawing.Size(261, 47);
            this.btnClearCompleted.TabIndex = 5;
            this.btnClearCompleted.Text = "Clear Completed";
            this.btnClearCompleted.UseVisualStyleBackColor = false;
            this.btnClearCompleted.Click += new System.EventHandler(this.btnClearCompletedTask_Click_Click);
            // 
            // Form1
            // 
            this.AcceptButton = this.btnAddTask;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(784, 761);
            this.Controls.Add(this.btnClearCompleted);
            this.Controls.Add(this.btnClearTasks);
            this.Controls.Add(this.btnDeleteTask);
            this.Controls.Add(this.chkBoxTasks);
            this.Controls.Add(this.btnAddTask);
            this.Controls.Add(this.txtTask);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "To-Do List";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtTask;
        private System.Windows.Forms.Button btnAddTask;
        private System.Windows.Forms.CheckedListBox chkBoxTasks;
        private System.Windows.Forms.Button btnDeleteTask;
        private System.Windows.Forms.Button btnClearTasks;
        private System.Windows.Forms.Button btnClearCompleted;
    }
}

