using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace WindowsFormsApplication29
{
    public partial class Form1 : Form
    {
        private string projectRoot;
        private string filePath;
        private List<string> notes = new List<string>();

        public Form1()
        {
            InitializeComponent();
            projectRoot = Path.GetFullPath(Path.Combine
                           (AppDomain.CurrentDomain.BaseDirectory, @"..\..\"));
            filePath = Path.Combine(projectRoot, "notes.txt");

            if (!File.Exists("notes.txt")) 
            {
                File.Create("notes.txt");
            }
        }

        void LoadNotes()
        {
            listBox1.Items.Clear();

            if (File.Exists(filePath))
            {
                notes = File.ReadAllLines(filePath).ToList();

                foreach (string note in notes)
                {
                    listBox1.Items.Add(note);
                }

            }
        }

        void AddNotes()
        {
            if (string.IsNullOrEmpty(txtNote.Text))
            {
                MessageBox.Show("Please Enter a note. ");
                return;
            }

            string note = txtNote.Text;
             
            notes.Add(note);
            File.WriteAllLines(filePath, notes);
            txtNote.Clear();
            LoadNotes();
        }

        void removeNote()
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a note to review. ");
                return;
            }
            notes.RemoveAt(listBox1.SelectedIndex);
            File.WriteAllLines(filePath, notes);
            LoadNotes();
            MessageBox.Show ("Your note had been removed. ");
        }

        void clearNote()
        {
            if (listBox1.Items.Count ==0)
            {
                MessageBox.Show("There is nothing to be remove. ");
                return;
            }
            else
            {
                notes.Clear();
                File.WriteAllText(filePath, " ");
                listBox1.Items.Clear();
                MessageBox.Show("Notes have been cleared");
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadNotes();
        }
         
     
        private void button3_Click(object sender, EventArgs e)
        {
         
          clearNote();
        }
        private void button1_Click(object sender, EventArgs e)
        {
         removeNote();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            AddNotes();
        }
    
    }

}




