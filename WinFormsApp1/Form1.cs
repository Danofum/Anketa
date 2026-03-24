using System.Net;
using System.Net.Mail;

namespace WinFormsApp1

{
    public partial class zodiak : Form
    {
        public zodiak()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        
        private void button1_Click(object sender, EventArgs e)
        {
            if (listBox2.SelectedItem != null)
            {

                string hero = listBox2.SelectedItem.ToString();

                listBox1.Items.Add(hero);

                listBox2.Items.Remove(hero);
            }

            else
            {
                MessageBox.Show("Сначала нужно выбрать героя в левом списке");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //string FIO = firstName.Text;
            //string food = favoriteFood.Text;
            //string birthDay = dateTimePicker.Value.ToShortDateString();
            //string movie = movieWatch.SelectedItem.ToString();
            //string zodiak = zodiakCheck.SelectedItem.ToString();
            string bestHeroes = "Любимый герой: ";
            string allData = $"ФИО: {firstName.Text}\n" + $"Любимая еда: {favoriteFood.Text}\n" + $"Дата рождения: {dateTimePicker.Value.ToShortDateString()}\n" + $"Знак зодиака: {zodiakCheck.SelectedItem.ToString()}\n" + $"Любимая музыкальная группа: {favoriteMusicGroup.Text}\n" + $"Любимая книга: {favoriteBook.Text}\n" + $"Любимый фильм: {movieWatch.SelectedItem.ToString()}\n" + bestHeroes;
            foreach (var item in listBox1.Items)

            {
                allData += item.ToString() + "; ";
            }

            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("ter44daniil@gmail.com");
                mail.To.Add("daniil.kudrin2000@bk.ru");
                mail.Subject = "Анкета пользователя";
                mail.Body = allData;

                SmtpClient client = new SmtpClient("smtp.gmail.com", 587);
                client.EnableSsl = true;
                client.Credentials = new NetworkCredential("ter44daniil@gmail.com", "scjf lxdi dfcy rzgf");

                client.Send(mail);
                MessageBox.Show("Анкета успешно отправлена на почту!");

            }
            catch (Exception ex) 
                {
                    MessageBox.Show("Ошибка при отправке: " + ex.Message);
                }

            }
    }
}
