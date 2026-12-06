using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {

        private List<Program.Book> books = new List<Program.Book>();
        private string filePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "HomeLibrary",
            "books.txt");

        private string boolpath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "HomeLibrary",
            "helpy.txt");

        private string folderPath = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
    "HomeLibrary");

        int[] bro;

        public Form1()
        {
            InitializeComponent();
            books = Program.Book.Load(filePath);
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            AutoSize = false;
            Directory.CreateDirectory(folderPath);
            //if (File.Exists(boolpath))
                //bro = new int[2] { int.Parse(File.ReadAllText(boolpath).First().ToString()), int.Parse(File.ReadAllText(boolpath).Last().ToString()) };
            /*else
            {
                File.CreateText(boolpath).WriteLine("00");
            }*/

            /*if (bro[0] == 1)
            {
                label7.Hide();
            }
            if(bro[1] == 1)
            {
                label8.Hide();
            }*/
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            var genre = textBox6.Text.Split(';');

            var book = new Program.Book(
                textBox1.Text,
                textBox2.Text,
                textBox3.Text,
                textBox4.Text,
                textBox5.Text,
                genre
            );

            books.Add(book);
            Program.Book.Save(books, filePath);
            
        }
        private void RefreshBooks(ListBox listBox22)
        {
            listBox22.Items.Clear();

            foreach (var book in books)
            {
                listBox22.Items.Add($"{book.Title} | {book.Author} | {book.Year} | {book.Place} | {book.Status} | {string.Join(";", book.Genre)}");
            }
        }
        private void RefreshBooks(ListBox listBox22, List<Program.Book> bookss)
        {
            listBox22.Items.Clear();

            foreach (var book in bookss)
            {
                listBox22.Items.Add($"{book.Title} | {book.Author} | {book.Year} | {book.Place} | {book.Status} | {string.Join(";", book.Genre)}");
            }
        }

        private void книги_SelectedIndexChanged(object sender, EventArgs e)
        {
            Dock = DockStyle.Fill;
           
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            RefreshBooks(книги);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string bb = textBox1.Text;
            Program.Book.Remove(books, bb);
            Program.Book.Save(books, filePath);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            string changeId = textBox7.Text;
            string change = textBox8.Text;
            string title = textBox9.Text;

            foreach (var item in books)
            {
                if(item.Title == title)
                {
                    Program.Book.ChangeOfBook(item, changeId, change);
                }
            }
            Program.Book.Save(books, filePath);


        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            
            var genre = textBox6.Text.Split(';');
            List<Program.Book> bookss = new List<Program.Book>();
            var book = new Program.Book(
                textBox1.Text,
                textBox2.Text,
                textBox3.Text,
                textBox4.Text,
                textBox5.Text,
                genre);

            foreach (var item in books)
            {
                
                bool[] flags = new bool[6];
                if(item.Title == book.Title||book.Title=="")
                    flags[0] = true;
                if (item.Author == book.Author || book.Author == "")
                    flags[1] = true;
                if (item.Year == book.Year || book.Year == "")
                    flags[2] = true;
                if (item.Place == book.Place || book.Place == "")
                    flags[3] = true;
                if (item.Status == book.Status || book.Status == "")
                    flags[4] = true;
                foreach (var item1 in item.Genre)
                {
                    foreach (var item2 in book.Genre)
                    {
                        if (item1 == item2 || item2=="")
                        {
                            flags[5] = true;
                            break;
                        }
                    }
                    if (flags[5] == true)
                        break;
                }
                
                if (flags[0] && flags[1] && flags[2] && flags[3] && flags[4] && flags[5])
                {
                    bookss.Add(item);

                }
                

                

            }
            RefreshBooks(книги, bookss);
            Program.Book.Save(books, filePath);
        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {
            label7.Hide();
            //File.WriteAllText(boolpath, "1" + bro[1]);

        }

        private void label8_Click(object sender, EventArgs e)
        {
            label8.Hide();
            //File.WriteAllText(boolpath, bro[0]+"1"  );
        }
    }
}
