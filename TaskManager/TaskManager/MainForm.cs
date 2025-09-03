/*
 * Created by SharpDevelop.
 * User: jacob
 * Date: 28/02/2024
 * Time: 8:19 pm
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace TaskManager
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class Form1 : Form
	{
		public Form1()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
	  		
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		 private List<string> tasks = new List<string>();
		 
		
		void Button1Click(object sender, EventArgs e)
		{
			
			if (!string.IsNullOrWhiteSpace(TaskTextBox.Text))
        {
            tasks.Add(TaskTextBox.Text);
            TaskListBox.Items.Add(TaskTextBox.Text);
            TaskTextBox.Clear();
        }
		}
		void Button2Click(object sender, EventArgs e)
		{
			if (TaskListBox.SelectedIndex >= 0)
        {
            tasks.RemoveAt(TaskListBox.SelectedIndex);
            TaskListBox.Items.RemoveAt(TaskListBox.SelectedIndex);
        }
		}
		void Button3Click(object sender, EventArgs e)
		{
			tasks.Clear();
        TaskListBox.Items.Clear();
		}
		void Label2Click(object sender, EventArgs e)
		{
			Application.Exit();
		}
		
	}
}
