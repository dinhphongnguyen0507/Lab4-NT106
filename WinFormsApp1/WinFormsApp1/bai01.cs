using System;
using System.IO;        
using System.Net;         
using System.Threading.Tasks;
using System.Windows.Forms;
namespace WinFormsApp1
{
    public partial class bai01 : Form
    {
        private static readonly HttpClient client = new HttpClient();
        public bai01()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void bai01_Load(object sender, EventArgs e)
        {

        }
        private string getHTML(string szURL)
        {
            WebRequest request = WebRequest.Create(szURL);

            WebResponse response = request.GetResponse();

            Stream dataStream = response.GetResponseStream();

            StreamReader reader = new StreamReader(dataStream);

            string responseFromServer = reader.ReadToEnd();
            
            response.Close();
            return responseFromServer;
            
}

        private async void GetBtn_Click(object sender, EventArgs e)
        {
            string url = urlTxt.Text.Trim();
            if (string.IsNullOrWhiteSpace(url))
            {
                MessageBox.Show("Vui lòng nhập đẩy đủ URL please ! ");
                return;
            }
            try
            {
                GetBtn.Enabled = false;
                hienthinoidungRichTxt.Text = "Xin Đại Vương đợi tí , đang tải nội dung...";
                string context = await Task.Run(() => getHTML(url));
                hienthinoidungRichTxt.Text = context;
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Lỗi kết nối hoặc đường dẫn không tồn tại:\n{ex.Message}", "Lỗi mạng");
                hienthinoidungRichTxt.Clear();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi không nguyên do!");
                hienthinoidungRichTxt.Clear();
            }
            finally
            {
                GetBtn.Enabled = true;
            }
        }
    }
}
