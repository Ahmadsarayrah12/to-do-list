using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace to_do_list
{
    public partial class Form1 : Form
    {
        private string saveFilePath = "tasks.txt";
       
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (File.Exists(saveFilePath))
            {
                string[] savedTasks = File.ReadAllLines(saveFilePath);
                foreach (string taskLine in savedTasks)
                {
                    if (!string.IsNullOrWhiteSpace(taskLine))
                    {
                        
                        if (taskLine.StartsWith("[1] "))
                        {
                            chkBoxTasks.Items.Add(taskLine.Substring(4), true);
                        }
                        else if (taskLine.StartsWith("[0] "))
                        {
                            chkBoxTasks.Items.Add(taskLine.Substring(4), false);
                        }
                        else
                        {
                            chkBoxTasks.Items.Add(taskLine, false);
                        }
                    }
                }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
             List<string> tasksToSave = new List<string>();
            for (int i = 0; i < chkBoxTasks.Items.Count; i++)
            {
                bool isChecked = chkBoxTasks.GetItemChecked(i);
                string text = chkBoxTasks.Items[i].ToString();
                tasksToSave.Add($"[{(isChecked ? "1" : "0")}] {text}");
            }
            File.WriteAllLines(saveFilePath, tasksToSave);
        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            string newTask = txtTask.Text.Trim();

            if (string.IsNullOrWhiteSpace(newTask))
            {
                MessageBox.Show("Please enter a task!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (chkBoxTasks.Items.Contains(newTask))
            {
                MessageBox.Show("This task already exists!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            chkBoxTasks.Items.Add(newTask, false);
            txtTask.Clear();
            txtTask.Focus();
        }

        private void btnDeleteTask_Click(object sender, EventArgs e)
        {
            if (chkBoxTasks.SelectedItem == null)
            {
                MessageBox.Show("Please select a task to delete!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedIndex = chkBoxTasks.SelectedIndex;
            chkBoxTasks.Items.RemoveAt(selectedIndex);
        }

        private void btnClearTasks_Click(object sender, EventArgs e)
        {
            if (chkBoxTasks.Items.Count == 0)
            {
                MessageBox.Show("The list is already empty!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete all tasks?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                chkBoxTasks.Items.Clear();
            }
        }



        private void btnClearCompletedTask_Click_Click(object sender, EventArgs e)
        {
           
            if (chkBoxTasks.CheckedItems.Count == 0)
            {
                MessageBox.Show("There are no completed tasks to delete!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Do you want to delete all completed tasks?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                for (int i = chkBoxTasks.Items.Count - 1; i >= 0; i--)
                {
                    if (chkBoxTasks.GetItemChecked(i))
                    {
                        chkBoxTasks.Items.RemoveAt(i);
                    }
                }
            }
        }

    }
}



