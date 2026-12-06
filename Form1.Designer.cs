namespace WindowsFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;

        private System.Windows.Forms.ListBox книги;

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.TextBox textBox6;
        private System.Windows.Forms.TextBox textBox7;
        private System.Windows.Forms.TextBox textBox8;
        private System.Windows.Forms.TextBox textBox9;

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();

            this.книги = new System.Windows.Forms.ListBox();

            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.textBox7 = new System.Windows.Forms.TextBox();
            this.textBox8 = new System.Windows.Forms.TextBox();
            this.textBox9 = new System.Windows.Forms.TextBox();

            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();

            this.SuspendLayout();

            var background = System.Drawing.Color.FromArgb(245, 247, 250);
            var accent = System.Drawing.Color.FromArgb(45, 105, 205);

            var root = new System.Windows.Forms.TableLayoutPanel();
            root.Dock = System.Windows.Forms.DockStyle.Fill;
            root.Padding = new System.Windows.Forms.Padding(20);
            root.BackColor = background;
            root.ColumnCount = 1;
            root.RowCount = 3;
            root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(
                System.Windows.Forms.SizeType.Percent, 100F));
            root.RowStyles.Add(new System.Windows.Forms.RowStyle(
                System.Windows.Forms.SizeType.Absolute, 56F));
            root.RowStyles.Add(new System.Windows.Forms.RowStyle(
                System.Windows.Forms.SizeType.Percent, 100F));
            root.RowStyles.Add(new System.Windows.Forms.RowStyle(
                System.Windows.Forms.SizeType.Absolute, 305F));

            var title = new System.Windows.Forms.Label();
            title.Text = "Библиотека";
            title.Font = new System.Drawing.Font(
                "Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            title.ForeColor = System.Drawing.Color.FromArgb(35, 45, 60);
            title.Dock = System.Windows.Forms.DockStyle.Fill;
            title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            root.Controls.Add(title, 0, 0);

            // Список книг
            this.книги.Dock = System.Windows.Forms.DockStyle.Fill;
            this.книги.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.книги.BackColor = System.Drawing.Color.White;
            this.книги.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.книги.IntegralHeight = false;
            this.книги.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.книги.SelectedIndexChanged +=
                new System.EventHandler(this.книги_SelectedIndexChanged);
            root.Controls.Add(this.книги, 0, 1);

            var sections = new System.Windows.Forms.TableLayoutPanel();
            sections.Dock = System.Windows.Forms.DockStyle.Fill;
            sections.ColumnCount = 2;
            sections.RowCount = 1;
            sections.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(
                System.Windows.Forms.SizeType.Percent, 62F));
            sections.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(
                System.Windows.Forms.SizeType.Percent, 38F));
            sections.RowStyles.Add(new System.Windows.Forms.RowStyle(
                System.Windows.Forms.SizeType.Percent, 100F));

            var booksGroup = new System.Windows.Forms.GroupBox();
            booksGroup.Text = "Книги и поиск";
            booksGroup.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            booksGroup.ForeColor = System.Drawing.Color.FromArgb(45, 55, 70);
            booksGroup.BackColor = System.Drawing.Color.White;
            booksGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            booksGroup.Padding = new System.Windows.Forms.Padding(12);
            booksGroup.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);

            var editGroup = new System.Windows.Forms.GroupBox();
            editGroup.Text = "Редактирование";
            editGroup.Font = booksGroup.Font;
            editGroup.ForeColor = booksGroup.ForeColor;
            editGroup.BackColor = System.Drawing.Color.White;
            editGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            editGroup.Padding = new System.Windows.Forms.Padding(12);
            editGroup.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);

            sections.Controls.Add(booksGroup, 0, 0);
            sections.Controls.Add(editGroup, 1, 0);
            root.Controls.Add(sections, 0, 2);

            // Поля книги
            var bookFields = new System.Windows.Forms.TableLayoutPanel();
            bookFields.Dock = System.Windows.Forms.DockStyle.Fill;
            bookFields.ColumnCount = 3;
            bookFields.RowCount = 8;

            for (int i = 0; i < 3; i++)
                bookFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Percent, 33.333F));

            bookFields.RowStyles.Add(new System.Windows.Forms.RowStyle(
                System.Windows.Forms.SizeType.Absolute, 22F));
            bookFields.RowStyles.Add(new System.Windows.Forms.RowStyle(
                System.Windows.Forms.SizeType.Absolute, 35F));
            bookFields.RowStyles.Add(new System.Windows.Forms.RowStyle(
                System.Windows.Forms.SizeType.Absolute, 22F));
            bookFields.RowStyles.Add(new System.Windows.Forms.RowStyle(
                System.Windows.Forms.SizeType.Absolute, 35F));
            bookFields.RowStyles.Add(new System.Windows.Forms.RowStyle(
                System.Windows.Forms.SizeType.Absolute, 44F));
            bookFields.RowStyles.Add(new System.Windows.Forms.RowStyle(
                System.Windows.Forms.SizeType.Absolute, 44F));
            bookFields.RowStyles.Add(new System.Windows.Forms.RowStyle(
                System.Windows.Forms.SizeType.Absolute, 25F));
            bookFields.RowStyles.Add(new System.Windows.Forms.RowStyle(
                System.Windows.Forms.SizeType.Percent, 100F));

            SetLabel(this.label1, "Название");
            SetLabel(this.label2, "Автор");
            SetLabel(this.label3, "Год");
            SetLabel(this.label4, "Место");
            SetLabel(this.label5, "Статус");
            SetLabel(this.label6, "Жанры");

            SetTextBox(this.textBox1);
            SetTextBox(this.textBox2);
            SetTextBox(this.textBox3);
            SetTextBox(this.textBox4);
            SetTextBox(this.textBox5);
            SetTextBox(this.textBox6);

            bookFields.Controls.Add(this.label1, 0, 0);
            bookFields.Controls.Add(this.label2, 1, 0);
            bookFields.Controls.Add(this.label3, 2, 0);
            bookFields.Controls.Add(this.textBox1, 0, 1);
            bookFields.Controls.Add(this.textBox2, 1, 1);
            bookFields.Controls.Add(this.textBox3, 2, 1);

            bookFields.Controls.Add(this.label4, 0, 2);
            bookFields.Controls.Add(this.label5, 1, 2);
            bookFields.Controls.Add(this.label6, 2, 2);
            bookFields.Controls.Add(this.textBox4, 0, 3);
            bookFields.Controls.Add(this.textBox5, 1, 3);
            bookFields.Controls.Add(this.textBox6, 2, 3);

            SetButton(this.button1, "Добавить", accent);
            SetButton(this.button2, "Удалить",
                System.Drawing.Color.FromArgb(190, 65, 65));
            SetButton(this.button3, "Показать все",
                System.Drawing.Color.FromArgb(80, 95, 115));
            SetButton(this.button5, "Показать список по критериям", accent);

            this.button1.Click += new System.EventHandler(this.button1_Click);
            this.button2.Click += new System.EventHandler(this.button2_Click);
            this.button3.Click += new System.EventHandler(this.button3_Click);
            this.button5.Click += new System.EventHandler(this.button5_Click);

            bookFields.Controls.Add(this.button1, 0, 4);
            bookFields.Controls.Add(this.button2, 1, 4);
            bookFields.Controls.Add(this.button3, 2, 4);
            bookFields.Controls.Add(this.button5, 0, 5);
            bookFields.SetColumnSpan(this.button5, 3);

            SetLabel(this.label8, "Жанры указывайте через «;».");
            this.label8.ForeColor = System.Drawing.Color.DimGray;
            bookFields.Controls.Add(this.label8, 0, 6);
            bookFields.SetColumnSpan(this.label8, 3);

            SetLabel(this.label7,
                "Для удаления укажите название. Для поиска заполните критерии.");
            this.label7.ForeColor = System.Drawing.Color.DimGray;
            bookFields.Controls.Add(this.label7, 0, 7);
            bookFields.SetColumnSpan(this.label7, 3);

            booksGroup.Controls.Add(bookFields);

            // Редактирование книги
            var editFields = new System.Windows.Forms.TableLayoutPanel();
            editFields.Dock = System.Windows.Forms.DockStyle.Fill;
            editFields.ColumnCount = 2;
            editFields.RowCount = 7;
            editFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(
                System.Windows.Forms.SizeType.Percent, 50F));
            editFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(
                System.Windows.Forms.SizeType.Percent, 50F));

            editFields.RowStyles.Add(new System.Windows.Forms.RowStyle(
                System.Windows.Forms.SizeType.Absolute, 22F));
            editFields.RowStyles.Add(new System.Windows.Forms.RowStyle(
                System.Windows.Forms.SizeType.Absolute, 38F));
            editFields.RowStyles.Add(new System.Windows.Forms.RowStyle(
                System.Windows.Forms.SizeType.Absolute, 22F));
            editFields.RowStyles.Add(new System.Windows.Forms.RowStyle(
                System.Windows.Forms.SizeType.Absolute, 38F));
            editFields.RowStyles.Add(new System.Windows.Forms.RowStyle(
                System.Windows.Forms.SizeType.Absolute, 22F));
            editFields.RowStyles.Add(new System.Windows.Forms.RowStyle(
                System.Windows.Forms.SizeType.Absolute, 38F));
            editFields.RowStyles.Add(new System.Windows.Forms.RowStyle(
                System.Windows.Forms.SizeType.Percent, 100F));

            SetLabel(this.label9, "Что изменить");
            SetLabel(this.label10, "Новое значение");
            SetLabel(this.label11, "Название книги");

            SetTextBox(this.textBox7);
            SetTextBox(this.textBox8);
            SetTextBox(this.textBox9);

            editFields.Controls.Add(this.label9, 0, 0);
            editFields.Controls.Add(this.textBox7, 0, 1);
            editFields.SetColumnSpan(this.textBox7, 2);

            editFields.Controls.Add(this.label10, 0, 2);
            editFields.Controls.Add(this.textBox8, 0, 3);
            editFields.SetColumnSpan(this.textBox8, 2);

            editFields.Controls.Add(this.label11, 0, 4);
            editFields.Controls.Add(this.textBox9, 0, 5);
            editFields.SetColumnSpan(this.textBox9, 2);

            SetButton(this.button4, "Сохранить изменение", accent);
            this.button4.Click += new System.EventHandler(this.button4_Click);
            editFields.Controls.Add(this.button4, 0, 6);
            editFields.SetColumnSpan(this.button4, 2);

            editGroup.Controls.Add(editFields);

            // Существующие обработчики оставлены подключёнными.
            this.textBox1.TextChanged +=
                new System.EventHandler(this.textBox1_TextChanged);
            this.textBox2.TextChanged +=
                new System.EventHandler(this.textBox2_TextChanged);
            this.textBox3.TextChanged +=
                new System.EventHandler(this.textBox3_TextChanged);
            this.textBox4.TextChanged +=
                new System.EventHandler(this.textBox4_TextChanged);
            this.textBox5.TextChanged +=
                new System.EventHandler(this.textBox5_TextChanged);
            this.textBox6.TextChanged +=
                new System.EventHandler(this.textBox6_TextChanged);
            this.textBox7.TextChanged +=
                new System.EventHandler(this.textBox7_TextChanged);
            this.textBox8.TextChanged +=
                new System.EventHandler(this.textBox8_TextChanged);
            this.textBox9.TextChanged +=
                new System.EventHandler(this.textBox9_TextChanged);

            this.label1.Click +=
                new System.EventHandler(this.label1_Click);
            this.label7.Click +=
                new System.EventHandler(this.label7_Click);
            this.label8.Click +=
                new System.EventHandler(this.label8_Click);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 760);
            this.MinimumSize = new System.Drawing.Size(900, 650);
            this.BackColor = background;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Text = "Библиотека";
            this.Controls.Add(root);
            this.Load += new System.EventHandler(this.Form1_Load);

            this.ResumeLayout(false);
        }

        private static void SetLabel(
            System.Windows.Forms.Label label, string text)
        {
            label.Text = text;
            label.Dock = System.Windows.Forms.DockStyle.Fill;
            label.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            label.Font = new System.Drawing.Font("Segoe UI", 9F);
            label.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        }

        private static void SetTextBox(System.Windows.Forms.TextBox textBox)
        {
            textBox.Dock = System.Windows.Forms.DockStyle.Fill;
            textBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            textBox.Margin = new System.Windows.Forms.Padding(4, 2, 4, 7);
        }

        private static void SetButton(
            System.Windows.Forms.Button button,
            string text,
            System.Drawing.Color color)
        {
            button.Text = text;
            button.Dock = System.Windows.Forms.DockStyle.Fill;
            button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = color;
            button.ForeColor = System.Drawing.Color.White;
            button.Font = new System.Drawing.Font(
                "Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            button.Margin = new System.Windows.Forms.Padding(4);
            button.Cursor = System.Windows.Forms.Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }
    }
}
