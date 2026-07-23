using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudyLink
{
    public partial class Form1 : Form
    {
        string location;
        string subject;
        string grade;
        string tutors;
        string hours;
        double price;
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            listBox1.Items.Add("Name           Surname     Email");
            listBox1.Items.Add("-------------------------------------------------------------");
            listBox1.Items.Add("Itumeleng     Maleka       itu@gmail.com");
            listBox1.Items.Add("Tholoana     Mothibi        thuli@gmail.com");
            listBox1.Items.Add("Tshegofatso Stone         tshego@gmail.com");
            listBox1.Items.Add("Khuthadzo    Modau        khuthi@gmail.com");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try 
            {
                string name = textBox1.Text;
                string surname = textBox4.Text;
                string email = textBox3.Text;

                Locations();
                Subjects();
                Grades();
                Hours();

                MessageBox.Show("Name: " + name + "\nSurname: " + surname + "\nEmail: " + email + "\nLocation: " + location + "\nGrade: " + grade + "\nSubject: " + subject + "\nTutors: " + tutors + "\nHours: " + hours + "\nPrice: " + price);
                
                Clear();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        public void Locations()
        {
             location = comboBox3.SelectedIndex.ToString();

            if (location == "0")
            {
                location = "NWU";
                //MessageBox.Show("Location: Pretoria");
            }
            else if (location == "1")
            {
                location = "Johannesburg";
                //MessageBox.Show("Location: Johannesburg");
            }
            else if (location == "2")
            {
                location = "Community Hall";
                //MessageBox.Show("Location: Community Hall");
            }
            else
            {
                MessageBox.Show("Please select a location");
            }
        }
        public void Grades()
        {
            grade = comboBox2.SelectedIndex.ToString();
            if (grade == "0")
            {
                grade = " 10";
                //MessageBox.Show("Grade: Grade 10");
            }
            else if (grade == "1")
            {
                grade = " 11";
                //MessageBox.Show("Grade: Grade 11");
            }
            else if (grade == "2")
            {
                grade = " 12";
                //MessageBox.Show("Grade: Grade 12");
            }
            else 
            {
                MessageBox.Show("Please select a grade");
            }
        }
        public void Subjects()
        {
            subject = comboBox1.SelectedIndex.ToString();
            if (subject == "0")
            {
                subject = "Maths";
                tutors = "Itumeleng Maleka";
            }
            else if (subject == "1")
            {
                subject = "Physics";
                tutors = "Tholoana Mothibi";
                //MessageBox.Show("Subject: English");
            }
            else if (subject == "2")
            {
                subject = "Accounting";
                tutors = "Tshegofatso Stone";
                //MessageBox.Show("Subject: Science");
            }
            else
            {
                MessageBox.Show("Please select a subject");
            }
        }
        public void Hours()
        {
            price = 150.00;

            if (radioButton1.Checked)
            {
                hours = "2 hours";
                price = 150.00 * 2;
                OutputPrice.Text = price.ToString("C");
            }
            else if (radioButton2.Checked)
            {
                hours = "3 hours";
                price = 150.00 * 3;
                OutputPrice.Text = price.ToString("C");
            }
            else if (radioButton3.Checked)
            {
                hours = "4 hours";
                price = 150.00 * 4;
                OutputPrice.Text = price.ToString("C");
            }
            else if (radioButton4.Checked)
            {
                hours = "5 hours";
                price = 150.00 * 5;
                OutputPrice.Text = price.ToString("C");
            }
            else if (radioButton5.Checked)
            {
                hours = "6 hours";
                price = 150.00 * 6;
                OutputPrice.Text = price.ToString("C");
            }
            else
            {
                //MessageBox.Show("Please select hours");
            }

            
        }
       
        public void Clear()
        {
            textBox1.Clear();
            //textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;
            radioButton5.Checked = false;
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            Hours();
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }
    }
}
