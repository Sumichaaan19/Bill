/*
 * Created by SharpDevelop.
 * User: mario
 * Date: 6/5/2020
 * Time: 3:12 PM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Bill
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		
		void Button1Click(object sender, EventArgs e)
		
		{
			
			
		
		
		if(this.textBox1.Text =="yamete" && this.textBox2.Text=="kudasai")
		{
		
						
			
			timer1.Enabled = true;
				
				
			}
		
		else
		{
			label3.Text = "User & Password incorrect";
			
		}

		
		}
		void ProgressBar1Click(object sender, EventArgs e)
		{
	
		}
		
		
		
		
		
		void Timer1Tick(object sender, EventArgs e)
		{
			progressBar1.Value = progressBar1.Value + 2;
			if(progressBar1.Value>99)
				
			{
				
				Form1 f = new Form1();
				f.Show();
				this.Hide();
				timer1.Enabled=false;
				
				
			}
				
				
		}
		void Label3Click(object sender, EventArgs e)
		{
	
		}
		void MainFormLoad(object sender, EventArgs e)
		{
	
		}
		
}
}