/*
 * Created by SharpDevelop.
 * User: jacob
 * Date: 28/02/2024
 * Time: 8:19 pm
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace TaskManager
{
	partial class Form1
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.ListBox TaskListBox;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Button button2;
		private System.Windows.Forms.Button button3;
		private System.Windows.Forms.TextBox TaskTextBox;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
			this.TaskListBox = new System.Windows.Forms.ListBox();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.TaskTextBox = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// TaskListBox
			// 
			this.TaskListBox.BackColor = System.Drawing.Color.Pink;
			this.TaskListBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.TaskListBox.Font = new System.Drawing.Font("Microsoft YaHei", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.TaskListBox.FormattingEnabled = true;
			this.TaskListBox.ItemHeight = 28;
			this.TaskListBox.Items.AddRange(new object[] {
			"               𝕿𝖆𝖘𝖐 𝕷𝖎𝖘𝖙"});
			this.TaskListBox.Location = new System.Drawing.Point(28, 263);
			this.TaskListBox.Name = "TaskListBox";
			this.TaskListBox.Size = new System.Drawing.Size(290, 308);
			this.TaskListBox.TabIndex = 0;
			// 
			// button1
			// 
			this.button1.BackColor = System.Drawing.Color.Gold;
			this.button1.Font = new System.Drawing.Font("Showcard Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.button1.Location = new System.Drawing.Point(356, 263);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(94, 48);
			this.button1.TabIndex = 1;
			this.button1.Text = "Add Tasks";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.Button1Click);
			// 
			// button2
			// 
			this.button2.BackColor = System.Drawing.Color.RoyalBlue;
			this.button2.Font = new System.Drawing.Font("Showcard Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.button2.Location = new System.Drawing.Point(456, 263);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(95, 48);
			this.button2.TabIndex = 2;
			this.button2.Text = "Delete Tasks";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.Button2Click);
			// 
			// button3
			// 
			this.button3.BackColor = System.Drawing.Color.PaleGreen;
			this.button3.Font = new System.Drawing.Font("Showcard Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.button3.Location = new System.Drawing.Point(557, 263);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(94, 48);
			this.button3.TabIndex = 3;
			this.button3.Text = "Clear Tasks";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.Button3Click);
			// 
			// TaskTextBox
			// 
			this.TaskTextBox.BackColor = System.Drawing.Color.WhiteSmoke;
			this.TaskTextBox.Font = new System.Drawing.Font("Microsoft YaHei UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.TaskTextBox.ForeColor = System.Drawing.Color.Black;
			this.TaskTextBox.Location = new System.Drawing.Point(198, 191);
			this.TaskTextBox.Name = "TaskTextBox";
			this.TaskTextBox.Size = new System.Drawing.Size(387, 38);
			this.TaskTextBox.TabIndex = 4;
			// 
			// label1
			// 
			this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
			this.label1.Font = new System.Drawing.Font("Snap ITC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.Black;
			this.label1.Location = new System.Drawing.Point(42, 191);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(150, 38);
			this.label1.TabIndex = 5;
			this.label1.Text = "Task Manager :";
			// 
			// label2
			// 
			this.label2.BackColor = System.Drawing.SystemColors.HotTrack;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.Color.White;
			this.label2.Location = new System.Drawing.Point(658, 9);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(39, 40);
			this.label2.TabIndex = 6;
			this.label2.Text = "X";
			this.label2.Click += new System.EventHandler(this.Label2Click);
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.ClientSize = new System.Drawing.Size(709, 631);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.TaskTextBox);
			this.Controls.Add(this.button3);
			this.Controls.Add(this.button2);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.TaskListBox);
			this.ForeColor = System.Drawing.Color.Black;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
			this.Name = "Form1";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "TaskManager";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
