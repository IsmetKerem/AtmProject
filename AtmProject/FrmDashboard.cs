using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace AtmProject
{
    public partial class FrmDashboard : Form
    {
        public FrmDashboard()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=localhost;Initial Catalog=ATMDb;Integrated Security=True");

        public string hesap;
        private void Form2_Load(object sender, EventArgs e)
        {
            lblhesapno.Text= hesap;

            baglanti.Open();
            SqlCommand bakiye = new SqlCommand("Select * FROM TBLHESAP where HESAPNO=@p1",baglanti);
            bakiye.Parameters.AddWithValue("@p1", hesap);
            SqlDataReader dr2 = bakiye.ExecuteReader();
            while (dr2.Read()) 
            {
                lblbakiye.Text = dr2[1].ToString();
            }
            baglanti.Close();
            baglanti.Open();

            SqlCommand komut = new SqlCommand("Select * From TBLKISILER where HESAPNO=@p1",baglanti);
            komut.Parameters.AddWithValue("@p1", hesap);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read()) 
            {
                lbladsoyad.Text = dr[1] + " " + dr[2];
                lbltcno.Text = dr[3].ToString();
                lbltelefonno.Text = dr[4].ToString();
                
                
            }
            baglanti.Close();
             // Giden Tablosu 
           
            SqlCommand cmd = new SqlCommand("Select AD+' '+SOYAD as 'Alıcı',TUTAR From TBLHAREKET inner join TBLKISILER ON TBLKISILER.HESAPNO=TBLHAREKET.ALICI where GONDEREN=@P1", baglanti);
            cmd.Parameters.AddWithValue("@P1", lblhesapno.Text);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView2.DataSource = dt;


            // Gelen Tablosu
            SqlCommand cmd1 = new SqlCommand("SELECT AD+' '+SOYAD as 'GÖNDEREN',TUTAR FROM TBLHAREKET  inner join TBLKISILER ON TBLKISILER.HESAPNO=TBLHAREKET.GONDEREN where ALICI=@P1", baglanti);
            cmd1.Parameters.AddWithValue("@P1",lblhesapno.Text);
            SqlDataAdapter da2 =new SqlDataAdapter(cmd1);
            DataTable dt2 = new DataTable();
            da2.Fill(dt2);
            dataGridView1.DataSource = dt2;
        }

        private void btngonder_Click(object sender, EventArgs e)
        {
            // Alıcı Bakiye Arttırma
            baglanti.Open();
            SqlCommand komut = new SqlCommand("update TBLHESAP set BAKIYE=BAKIYE+@p1 where HESAPNO=@p2", baglanti);
            komut.Parameters.AddWithValue("@p1", decimal.Parse(txttutar.Text));
            komut.Parameters.AddWithValue("@p2",mskhesapno.Text);
            komut.ExecuteNonQuery();
            baglanti.Close() ;
            MessageBox.Show("İşlem Gerçekleşti");

            // Gönderen Hesap Azalma
            baglanti.Open();
            SqlCommand komut2 = new SqlCommand("update TBLHESAP set BAKIYE=BAKIYE-@k1 where HESAPNO=@k2", baglanti);
            komut2.Parameters.AddWithValue("@k1",decimal.Parse(txttutar.Text));
            komut2.Parameters.AddWithValue("@k2", hesap);
            komut2.ExecuteNonQuery();
            baglanti.Close() ;
            MessageBox.Show("İşlem Gerçekleşti");

            // hareket 
            baglanti.Open();
            SqlCommand komut3 = new SqlCommand("insert into TBLHAREKET (GONDEREN,ALICI,TUTAR) values (@h1,@h2,@h3)", baglanti);
            komut3.Parameters.AddWithValue("@h1",lblhesapno.Text);
            komut3.Parameters.AddWithValue("@h2", mskhesapno.Text);
            komut3.Parameters.AddWithValue("@h3",txttutar.Text);
            komut3.ExecuteNonQuery();
            baglanti.Close() ;


           

        }
    }
}
