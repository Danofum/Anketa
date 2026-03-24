namespace WinFormsApp1
{
    partial class zodiak
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            checkBox1 = new CheckBox();
            firstName = new TextBox();
            zodiakCheck = new ComboBox();
            favoriteFood = new TextBox();
            favoriteMusicGroup = new TextBox();
            favoriteBook = new TextBox();
            movieWatch = new ComboBox();
            listBox1 = new ListBox();
            listBox2 = new ListBox();
            button1 = new Button();
            button2 = new Button();
            dateTimePicker = new DateTimePicker();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 19);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 0;
            label1.Text = "ФИО друга";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 62);
            label2.Name = "label2";
            label2.Size = new Size(90, 15);
            label2.TabIndex = 1;
            label2.Text = "Дата рождения";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 105);
            label3.Name = "label3";
            label3.Size = new Size(79, 15);
            label3.TabIndex = 2;
            label3.Text = "Знак зодиака";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(25, 145);
            label4.Name = "label4";
            label4.Size = new Size(101, 15);
            label4.TabIndex = 3;
            label4.Text = "Любимое блюдо";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(25, 189);
            label5.Name = "label5";
            label5.Size = new Size(177, 15);
            label5.TabIndex = 4;
            label5.Text = "Любимая музыкальная группа";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(25, 270);
            label7.Name = "label7";
            label7.Size = new Size(94, 15);
            label7.TabIndex = 6;
            label7.Text = "Любимая книга";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(25, 309);
            label8.Name = "label8";
            label8.Size = new Size(191, 15);
            label8.TabIndex = 7;
            label8.Text = "Фильм для вечернего просмотра";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(25, 354);
            label9.Name = "label9";
            label9.Size = new Size(261, 15);
            label9.TabIndex = 8;
            label9.Text = "Супергерои, которые могут тебе понравиться";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(25, 228);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(155, 19);
            checkBox1.TabIndex = 9;
            checkBox1.Text = "Я полный гуманитарий";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // firstName
            // 
            firstName.Location = new Point(249, 16);
            firstName.Name = "firstName";
            firstName.Size = new Size(248, 23);
            firstName.TabIndex = 10;
            // 
            // zodiakCheck
            // 
            zodiakCheck.FormattingEnabled = true;
            zodiakCheck.Items.AddRange(new object[] { "Рыбы", "Телец", "Весы", "Рак", "Овен", "Скорпион", "Единорог" });
            zodiakCheck.Location = new Point(249, 102);
            zodiakCheck.Name = "zodiakCheck";
            zodiakCheck.Size = new Size(247, 23);
            zodiakCheck.TabIndex = 12;
            // 
            // favoriteFood
            // 
            favoriteFood.Location = new Point(249, 142);
            favoriteFood.Name = "favoriteFood";
            favoriteFood.Size = new Size(248, 23);
            favoriteFood.TabIndex = 13;
            // 
            // favoriteMusicGroup
            // 
            favoriteMusicGroup.Location = new Point(249, 189);
            favoriteMusicGroup.Name = "favoriteMusicGroup";
            favoriteMusicGroup.Size = new Size(248, 23);
            favoriteMusicGroup.TabIndex = 14;
            // 
            // favoriteBook
            // 
            favoriteBook.Location = new Point(249, 270);
            favoriteBook.Name = "favoriteBook";
            favoriteBook.Size = new Size(248, 23);
            favoriteBook.TabIndex = 15;
            // 
            // movieWatch
            // 
            movieWatch.FormattingEnabled = true;
            movieWatch.Items.AddRange(new object[] { "Рыбы", "Телец", "Весы", "Рак", "Овен", "Скорпион", "Единорог" });
            movieWatch.Location = new Point(250, 309);
            movieWatch.Name = "movieWatch";
            movieWatch.Size = new Size(247, 23);
            movieWatch.TabIndex = 16;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(295, 402);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(185, 169);
            listBox1.TabIndex = 17;
            // 
            // listBox2
            // 
            listBox2.FormattingEnabled = true;
            listBox2.Items.AddRange(new object[] { "Чёрная пантера", "Тор", "Человек-паук", "Чёрная вдова", "Бэтмен", "Зелёный фонарь", "Человек-муровей", "Чудо-женщина", "Соколиный глаз" });
            listBox2.Location = new Point(31, 402);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(185, 169);
            listBox2.TabIndex = 18;
            // 
            // button1
            // 
            button1.Location = new Point(234, 473);
            button1.Name = "button1";
            button1.Size = new Size(43, 27);
            button1.TabIndex = 19;
            button1.Text = ">>>";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(428, 589);
            button2.Name = "button2";
            button2.Size = new Size(84, 27);
            button2.TabIndex = 20;
            button2.Text = "Сохранить";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // dateTimePicker
            // 
            dateTimePicker.Location = new Point(249, 62);
            dateTimePicker.Name = "dateTimePicker";
            dateTimePicker.Size = new Size(248, 23);
            dateTimePicker.TabIndex = 21;
            // 
            // zodiak
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(533, 628);
            Controls.Add(dateTimePicker);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(listBox2);
            Controls.Add(listBox1);
            Controls.Add(movieWatch);
            Controls.Add(favoriteBook);
            Controls.Add(favoriteMusicGroup);
            Controls.Add(favoriteFood);
            Controls.Add(zodiakCheck);
            Controls.Add(firstName);
            Controls.Add(checkBox1);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "zodiak";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label7;
        private Label label8;
        private Label label9;
        private CheckBox checkBox1;
        private TextBox firstName;
        private ComboBox zodiakCheck;
        private TextBox favoriteFood;
        private TextBox favoriteMusicGroup;
        private TextBox favoriteBook;
        private ComboBox movieWatch;
        private ListBox listBox1;
        private ListBox listBox2;
        private Button button1;
        private Button button2;
        private DateTimePicker dateTimePicker;
    }
}
