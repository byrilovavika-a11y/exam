using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Airoprt
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var tip = textBox1.Text;
            string conStr = string.Format("SELECT        dbo.Airbus.Amount AS Мест, dbo.Types.Type AS 'Тип Самолета', dbo.Destination.Name AS Пункт," +
                " dbo.Sale.DateSale AS 'Дата продажи', dbo.Flights.Price AS 'Цена', dbo.Flights.DateFly AS 'дата вылета'" +
                "\r\nFROM            dbo.Airbus INNER JOIN" +
                "\r\n                         dbo.Types ON dbo.Airbus.TypeID = dbo.Types.id INNER JOIN" +
                "\r\n                         dbo.Flights ON dbo.Airbus.id = dbo.Flights.AirbusID INNER JOIN" +
                "\r\n                         dbo.Destination ON dbo.Flights.Destination = dbo.Destination.id INNER JOIN" +
                "\r\n                         dbo.Sale ON dbo.Flights.id = dbo.Sale.FlightID" +
                "\r\nWHERE        (dbo.Types.Type = N'{0}');", tip);
            using (SqlConnection connection = new SqlConnection(Program.connect))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand(conStr, connection);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string row = null;
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row += reader.GetName(i) + ": " + reader[i] + " ";
                            }
                            listBox1.Items.Add(row);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {


            using (SqlConnection connection = new SqlConnection(Program.connect))
            {
                try
                {
                    connection.Open();
                    string conStr = string.Format("SELECT        SUM(dbo.Flights.Price) AS 'Сумма продаж'" +
               "\r\nFROM            dbo.Airbus INNER JOIN" +
               "\r\n                         dbo.Flights ON dbo.Airbus.id = dbo.Flights.AirbusID INNER JOIN" +
               "\r\n                         dbo.Destination ON dbo.Flights.Destination = dbo.Destination.id INNER JOIN" +
               "\r\n                         dbo.Sale ON dbo.Flights.id = dbo.Sale.FlightID INNER JOIN" +
               "\r\n                         dbo.Types ON dbo.Airbus.TypeID = dbo.Types.id");
                    SqlCommand cmd = new SqlCommand(conStr, connection);
                    decimal summa = (decimal)cmd.ExecuteScalar();

                    listBox1.Items.Add("Сумма всех рейсов: " + summa );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

            using (SqlConnection connection = new SqlConnection(Program.connect))
            {
                try
                {
                    connection.Open();
                    string conStr = string.Format("SELECT        TOP (100) PERCENT dbo.Destination.Name AS Направление , COUNT(dbo.Destination.Name) AS [Купленых в этом году]\r\nFROM            dbo.Airbus INNER JOIN\r\n                         dbo.Flights ON dbo.Airbus.id = dbo.Flights.AirbusID INNER JOIN\r\n                         dbo.Destination ON dbo.Flights.Destination = dbo.Destination.id INNER JOIN\r\n                         dbo.Sale ON dbo.Flights.id = dbo.Sale.FlightID INNER JOIN\r\n                         dbo.Types ON dbo.Airbus.TypeID = dbo.Types.id\r\nGROUP BY dbo.Destination.Name\r\nORDER BY COUNT(dbo.Destination.Name) DESC");
                    SqlCommand cmd = new SqlCommand(conStr, connection);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string row = null;
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row += reader.GetName(i) + ": " + reader[i] + " ";
                            }
                            listBox1.Items.Add(row);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
