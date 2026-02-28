using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Arcena_IT201NS_Lesson3Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void DateEnrolled_Click(object sender, EventArgs e)
        {

        }

        private void StudentNo_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;

            comboBox1.Items.Add("BS Information Technology");
            comboBox1.Items.Add("BS Computer Engineering");
            comboBox1.Items.Add("BS Electrical Engineering");
            comboBox1.Items.Add("BS Computer Science");
            comboBox1.Items.Add("BS Mechanical Engineering");
            comboBox1.Items.Add("BS Industrial Engineering");

            comboBoxYearLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxYearLevel.Items.Add("1st Year");
            comboBoxYearLevel.Items.Add("2nd Year");
            comboBoxYearLevel.Items.Add("3rd Year");
            comboBoxYearLevel.Items.Add("4th Year");

            comboBoxScholar.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxScholar.Items.Add("Yes");
            comboBoxScholar.Items.Add("No");

            comboBoxMode.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxMode.Items.Add("Full Scholarship");
            comboBoxMode.Items.Add("Partial Scholarship");
            comboBoxMode.Items.Add("Self-Paying");
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void Downpayment_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        
        }

        private void textBox59_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {   
            // Row 1
            double lec1 = 0, lab1 = 0;
            double.TryParse(textLec1.Text, out lec1);
            double.TryParse(textLab1.Text, out lab1);
            textCred1.Text = (lec1 + lab1).ToString();

            // Row 2
            double lec2 = 0, lab2 = 0;
            double.TryParse(textLec2.Text, out lec2);
            double.TryParse(textLab2.Text, out lab2);
            textCred2.Text = (lec2 + lab2).ToString();

            // Row 3
            double lec3 = 0, lab3 = 0;
            double.TryParse(textLec3.Text, out lec3);
            double.TryParse(textLab3.Text, out lab3);
            textCred3.Text = (lec3 + lab3).ToString();

            // Row 4
            double lec4 = 0, lab4 = 0;
            double.TryParse(textLec4.Text, out lec4);
            double.TryParse(textLab4.Text, out lab4);
            textCred4.Text = (lec4 + lab4).ToString();

            // Row 5
            double lec5 = 0, lab5 = 0;
            double.TryParse(textLec5.Text, out lec5);
            double.TryParse(textLab5.Text, out lab5);
            textCred5.Text = (lec5 + lab5).ToString();

            // Row 6
            double lec6 = 0, lab6 = 0;
            double.TryParse(textLec6.Text, out lec6);
            double.TryParse(textLab6.Text, out lab6);
            textCred6.Text = (lec6 + lab6).ToString();

            // Row 7
            double lec7 = 0, lab7 = 0;
            double.TryParse(textLec7.Text, out lec7);
            double.TryParse(textLab7.Text, out lab7);
            textCred7.Text = (lec7 + lab7).ToString();

            double totalCredits = 0;
            double c1 = 0, c2 = 0, c3 = 0, c4 = 0, c5 = 0, c6 = 0, c7 = 0;

            double.TryParse(textCred1.Text, out c1);
            double.TryParse(textCred2.Text, out c2);
            double.TryParse(textCred3.Text, out c3);
            double.TryParse(textCred4.Text, out c4);
            double.TryParse(textCred5.Text, out c5);
            double.TryParse(textCred6.Text, out c6);
            double.TryParse(textCred7.Text, out c7);

            totalCredits = c1 + c2 + c3 + c4 + c5 + c6 + c7;
            TotalCreditUnitTextBox.Text = totalCredits.ToString("0");

            // Calculate Tuition Fee
            double totalLec = 0;
            double totalLab = 0;

            TextBox[] lecBoxes = { textLec1, textLec2, textLec3, textLec4, textLec5, textLec6, textLec7 };
            TextBox[] labBoxes = { textLab1, textLab2, textLab3, textLab4, textLab5, textLab6, textLab7 };

            for (int i = 0; i < 7; i++)
            {
                double lecVal, labVal;
                double.TryParse(lecBoxes[i].Text, out lecVal);
                double.TryParse(labBoxes[i].Text, out labVal);
                totalLec += lecVal;
                totalLab += labVal;

            }

            double lectureFeeTotal = totalLec * 1500.00; 
            double labFeeTotal = totalLab * 2500.00;     
            double totalTuition = lectureFeeTotal + labFeeTotal;

            textTotalTuitionFee.Text = totalTuition.ToString("N2");
            textComLabFee.Text = labFeeTotal.ToString("N2"); 
            textSapFee.Text = "2000.00";  
            textCiscoLabFee.Text = "4500.00"; 
            textExamBookletFee.Text = "450.00";

            double otherFees = 2000.00 + 4500.00 + 450.00 + labFeeTotal;
            textMiscFees.Text = otherFees.ToString("N2");
            textTotalOthFee.Text = otherFees.ToString("N2");

            double grandTotal = totalTuition + otherFees;
            textGrandTotal.Text = grandTotal.ToString("N2");
            textTotalTuitionAndFees.Text = grandTotal.ToString("N2");

            double downpayment = 8000.00;
            double balance = grandTotal - downpayment;
            double perInstallment = balance / 3;

            textDownpayment.Text = downpayment.ToString("N2");
            text1stInstallment.Text = perInstallment.ToString("N2");
            text2ndInstallment.Text = perInstallment.ToString("N2");
            text3rdInstallment.Text = perInstallment.ToString("N2");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Clears all Student Information textboxes
            textCourseCode1.Text = ""; textCourseCode2.Text = ""; textCourseCode3.Text = "";
            textCourseCode4.Text = ""; textCourseCode5.Text = ""; textCourseCode6.Text = "";
            textCourseCode7.Text = "";

            textSection1.Text = ""; textSection2.Text = ""; textSection3.Text = "";
            textSection4.Text = ""; textSection5.Text = ""; textSection6.Text = "";
            textSection7.Text = "";

            textDesc1.Text = ""; textDesc2.Text = ""; textDesc3.Text = "";
            textDesc4.Text = ""; textDesc5.Text = ""; textDesc6.Text = "";
            textDesc7.Text = "";

            textLec1.Text = ""; textLec2.Text = ""; textLec3.Text = "";
            textLec4.Text = ""; textLec5.Text = ""; textLec6.Text = "";
            textLec7.Text = "";

            textLab1.Text = ""; textLab2.Text = ""; textLab3.Text = "";
            textLab4.Text = ""; textLab5.Text = ""; textLab6.Text = "";
            textLab7.Text = "";

            textCred1.Text = ""; textCred2.Text = ""; textCred3.Text = "";
            textCred4.Text = ""; textCred5.Text = ""; textCred6.Text = "";
            textCred7.Text = "";

            TotalCreditUnitTextBox.Text = "";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textStudentName.Text = "";
            textStudentNo.Text = "";

            comboBox1.SelectedIndex = -1; // Program
            comboBoxYearLevel.SelectedIndex = -1;
            comboBoxScholar.SelectedIndex = -1;
            comboBoxMode.SelectedIndex = -1;
        }

        private void maskedTextBox6_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}
