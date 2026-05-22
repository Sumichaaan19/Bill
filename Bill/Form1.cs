/*
 * Created by SharpDevelop.
 * User: mario
 * Date: 6/5/2020
 * Time: 3:15 PM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Bill
{
	/// <summary>
	/// Description of Form1.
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
		
				
		String [,] trans = {{"Generation system ", "5.3188"},{"GRAM Charge ","0.2150"},{"ICERA Charge ","0.0402"},{"Transmission Dmnd","0.0000 "},{"Transmission syst ","0.9573"},{"System loss ","0.3824"}};
		String [,] distri  = {{"Distribution Dmnd","0.0000"},{"Distribution System", "0.5782"},{"Supply Retail ","0.0000"},{"Supply System ","0.6001"},{"\tMetering Retail ","5.000"},{"Metering System ","0.4326"},{"RFS CAPEX ","0.3682"}};
		String [,]  universal = {{"Missionary Elec ","0.1544"},{"Incentive for RED " , "0.0017"},{"Environmental ","0.0025"},{"Strndd contr Cost ","0.0000"},{"Stranded debt ","0.0428"},{"FIT-ALL (Rnwavle) ","0.0000"},{"FIT-ALL (Adjstmnt) ", "0.0000"},{"Loan Condonation ","0.0000"}};
		
		String [,]  vat = {{"Gen VAT Total ","0.6213"},{"GRAM VAT Total","0.0186"},{"ICERA VAT Total","0.0040"},{"Trnsmsn VAT total ", "0.1033"},{"SystmLss VAT total ","0.0445"},{"Distri VAT total ","0.0012"},{"Others VAT total ","0.0012"}};
		
		String [,]  other = {{"Lifeline subsidy ","0.0439"},{"Senior Citizen sub ","0.0003"},{"ICC Subsidy Adj. ","0.0000"},{"Reinsttd PPD Adj. ","0.0000"}};
		String [,]  names = {{"Ralph Jayson Santiago ","11111"},{"Jed Piansay ","22222"},{"Melchor Surat ","33333"},{"John Michael Surat ","44444"},{"Patrick Surat ","55555"},{"Elmira Jane Bartolome ","66666"},{"Joven Tolentino ","77777"}};
		String [,]  addr = {{"Bilad, Camiling ","11111"},{"Mangatarem ","22222"},{"Bacsay 1st ","33333"},{"Sinulatan ","44444"},{"Baryo Dapo ","55555"},{"Bayambang ","66666"},{"Tarlac ","77777"}};
		String [,]  account = {{"06-0672 / 0653 ","11111"},{"06-8678 / 9123 ","22222"},{"07-0000 / 9837 ","33333"},{"06-2839 / 2939 ","44444"},{"04 / 9394-8389 ","55555"},{"06-4893 / 8493 ","66666"},{"06-3920 / 3829 ","77777"}};
		String [,]  clas = {{"Residential ","11111"},{"Residential ","22222"},{"Commercial ","33333"},{"Residential ","44444"},{"Residential ","55555"},{"Residential ","66666"},{"Residential ","77777"}};
		String [,]  type = {{"R ","11111"},{"R ","22222"},{"C ","33333"},{"R ","44444"},{"R ","55555"},{"R ","66666"},{"R ","77777"}};
		
		
		
		
		
			void Form1Load(object sender, EventArgs e)
			{
			for(int line = 0; line < names.GetLength(0); line++)
			{
			for(int lane = 1; lane < names.GetLength(1); lane+=2)
			{
			Meters.Items.Add(names[line,lane]);
			}}}
		
			void Bo()
			{
				
				
						string ugh = "x";		
						var Bdate = DateTime.Now.ToString("MMM, yyyy");
						var now = DateTime.Now.AddMonths(-1);
						double old = double.Parse(Old.Text);
						double today = double.Parse(New.Text);
						double kwh = old-today, total = 0, subtotal = 0, distriotal1=0;
						var read = DateTime.Now.ToShortDateString();
						var date = DateTime.Now.ToLongDateString();
						var time = DateTime.Now.ToShortTimeString();
			
						Display.Items.Add("\t\t\t\tStatement of Account");
						Display.Items.Add("\t\t\t       " + date + " " + time);
						Display.Items.Add("");
			
			
						for (int line = 0; line < account.GetLength(0); line++)
			     		{
			     		for (int lane = 1; lane < account.GetLength(1); lane += 2)
			     		
			     		{
			     		for (int way = 0; way < account.GetLength(1); way++)
			     			
			     		if (account[line,way] == textBox1.Text)
			     		
			     		{
			     		Display.Items.Add("\tAccount#/Seq#: " + account[line,0]);
			     		Display.Items.Add("\t"+names[line,0]);
			     		Display.Items.Add("\t"+addr[line,0]);
			     		Display.Items.Add("");                 
			     		Display.Items.Add("\tBilling Month: " + Bdate + "\t\t\t Mult. 1");
			     		Display.Items.Add("\tMeter No. \t\t\t\t: " + float.Parse(textBox1.Text));
			     		Display.Items.Add("\tConsumer Class: " + clas[line,0] + "\t\t\t Type: " + type[line,0]);
			     		Display.Items.Add("");   
			  
			     		}}}
					if (today>old){
			     		kwh = today-old;
			     		}
			     	
			     		Display.Items.Add("\t------------ RDG DATE -------- READING ------ KWH USED ------ DKWH ------------");
			     		Display.Items.Add("\t\t " + read + "\t" + today + "\t\t" + kwh + "\t0");
			     		Display.Items.Add("\t\t " + now.ToShortDateString() + "\t" + old);
			     		Display.Items.Add("");
			     		Display.Items.Add("\t----------------------------- GENERATION   /   TRANSMISSION ----------------------------");
			     	
						for (int a = 0; a < trans.GetLength(0); a++)
			     		{
			     		for (int b = 0; b < trans.GetLength(1); b += 2)
			     		{
			    		for (int c = 1; c < trans.GetLength(1); c +=2)
			     		{
			     		total += kwh*double.Parse(trans[a,c]);
			     		subtotal+= total;
			     		distriotal1+=0;
			     			
			     		total = Math.Round(total,2);
			     		subtotal = Math.Round(subtotal,2);
			     		Display.Items.Add("\t\t"+trans[a,b] + "\t" + ugh + "\t" + trans[a,c] + "\t\t" + total);
			    		total = 0;
			     			
			     			
			     		}}}
			
						Display.Items.Add("\t\t\t\t\t\t    ----------------------------------");
			     		Display.Items.Add("\t\tGen & Trans Charges \t" + "subtotal\t\t" + subtotal.ToString());
			     		Display.Items.Add("\t------------------------------------- DISTRIBUTION CHARGES -----------------------------------");

						double distritotal = 0;
			     		double subtotal1 = 0;
			
			     		String adik ="5.00";
			     		for (int a=0; a <distri.GetLength(0); a++)
			     		{
			     		for (int b=0; b < distri.GetLength(1); b+=2)
			     		{
			     		for (int c=1; c < distri.GetLength(1); c+=2)
			     			
			     		{distritotal += kwh*double.Parse(distri[a,c]);
			     		if (distri[a,c]==distri[4,1])
			     		{
			     		Display.Items.Add("\t"+distri[a,b] + "\t" + ugh + "\t" + distri[a,c] + "\t\t" + adik);
			     		distritotal = 0;
						break;
			     		}
			     		subtotal1+=distritotal;
			     		subtotal+=distriotal1;
			     		distriotal1+=distritotal;
						distritotal = Math.Round(distritotal,2);
			     		subtotal1 = Math.Round(subtotal1,2);
			     		Display.Items.Add("\t\t"+distri[a,b] + "\t" + ugh + "\t" + distri[a,c] + "\t\t" + distritotal);
			     		distritotal = 0;
						}}}
			     		
						Display.Items.Add("\t\t\t\t\t\t    ----------------------------------");
			     			Display.Items.Add("\t\tDistribution Charges \t" + "subtotal\t\t" + subtotal1);
			     			Display.Items.Add("\t-------------------------------------- UNIVERSAL CHARGES ----------------------------------------");
			     		
						double unitotal =0;
			     		double subtot= 0;
			
			     		for (int a=0; a < universal.GetLength(0); a++)
			     		{
			     		for (int b=0; b < universal.GetLength(1); b+=2)
			     		{
			     		for (int c=1; c < universal.GetLength(1); c+=2)
			     		{
			     		unitotal += kwh * double.Parse(universal[a,c]);
			     		subtot+=unitotal;
			     		distriotal1+=0;
			     						
			     		unitotal = Math.Round(unitotal,2);
			     		subtot = Math.Round(subtot,2);
			     						
			     		Display.Items.Add("\t\t"+universal[a,b] + "\t" + ugh + "\t" + universal[a,c] + "\t\t" + unitotal);
			     		unitotal = 0;
			     										
			     		}}}
			    
			     		Display.Items.Add("\t\t\t\t\t\t    ----------------------------------");
			     		Display.Items.Add("\t\tUniversal Charges \t\t" + "subtotal\t\t" + subtot);
			     		Display.Items.Add("\t----------------------------------------- OTHER CHARGES -------------------------------------------");
			     			
			     			
			     		double othertotal = 0;
			     		double subtotals = 0;
			     			
			     			
			     		for (int a=0; a < other.GetLength(0); a++)
			     		{
			     		for (int b=0; b < other.GetLength(1); b+=2)
			     		{
			     		for (int c=1; c < other.GetLength(1); c+=2)
			     		{
			     		othertotal += kwh * double.Parse(other[a,c]);
			     		subtotals += othertotal;
			     		subtotal += othertotal;
			     		distriotal1+=0;
			     		othertotal = Math.Round(othertotal,2);
			     		subtotals = Math.Round(subtotals, 2);
			     		Display.Items.Add("\t\t"+other[a,b] + "\t" + ugh + "\t" + other[a,c] + "\t\t" + othertotal);
			     		othertotal = 0;
			     					
			     			}}}
			     			
		
			     			subtotal = Math.Round(subtotal,2);
			     			Display.Items.Add("\t\t\t\t\t\t    ----------------------------------");
			     			Display.Items.Add("\t\tOther Charges \t\t" + "subtotal\t\t" + subtotals);
			     			Display.Items.Add("");
			     			Display.Items.Add("\t\tBILL SUB TOTAL: \t\t\t      " + "Php " + subtotal);
			     			Display.Items.Add("\t------------------------------------- GOVERMENT CHARGES --------------------------------------");
			     			
			     			
			     			double subtotal3 = 0;
			     			double vattotal = 0;
			     			for (int a=0; a < vat.GetLength(0); a++)
			     			{
			     			for(int b=0; b < vat.GetLength(1); b+=2)
			     			{
			     			for (int c=1; c < vat.GetLength(1); c+=2)
			     			{
			     			vattotal += kwh * double.Parse(vat[a,c]);
			     			vattotal = Math.Round(vattotal,2);
			     			distritotal +=0;
			     			Display.Items.Add("\t\t"+vat[a,b] + "\t" + ugh + "\t" + vat[a,c] + "\t\t" + vattotal);
			     			
			     			}
			     			subtotal3+=vattotal;
			     			}
			     			subtotal3 = Math.Round(subtotal3,2);
			     			vattotal = 0;
			     			}
			     			
				var due = DateTime.Now;
			     			Display.Items.Add("\t\t\t\t\t\t    ----------------------------------");
			     			Display.Items.Add("\t\tTotal Goverment Charges \t" + "subtotal\t\t" + subtotal3);
			     			subtotal = Math.Round(subtotal,2);
			     			Display.Items.Add("");
			     			Display.Items.Add("\tCURRENT MONTH BILL: \t\t\t    " + "Php " + subtotal);
			     			Display.Items.Add("");
			     			Display.Items.Add("\tDUE DATE : " + due.AddDays(10).ToShortDateString());
			     			Display.Items.Add("");
			     			Display.Items.Add("\t\tNOTE:\tPlease pay this bill within ten (10) days upon");
			     			Display.Items.Add("\t\t\treciept hereof or we shall have to discontinue");
			     			Display.Items.Add("\t\t\tserving your electric needs.");
			 	
							}
				void Button1Click(object sender, EventArgs e)
				{
				if(textBox1.Text=="" || Old.Text=="" || New.Text=="")
				{
				MessageBox.Show("Please insert the Meter #");
				}
				else if(textBox1.Text!="11111" && textBox1.Text!="22222" && textBox1.Text!="33333" && textBox1.Text!="44444" && textBox1.Text!="55555" && textBox1.Text!="66666" && textBox1.Text!="77777")
				{
				MessageBox.Show("Select only Meter # on the samples");
				}
				else
				{
				Bo();
				}
				}}}
