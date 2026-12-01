using System.Net;
using System.IO;
namespace bai2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btndownload_Click(object sender, EventArgs e)
        {
            string url = txturl.Text.Trim();
            string fileurl = txtfile.Text.Trim();

            try
            {
                using (WebClient client = new WebClient())
                {
                    using (Stream respone = client.OpenRead(url))
                    {
                        using (StreamReader reader = new StreamReader(respone))
                        {
                            string html = reader.ReadToEnd();
                            rtbhtml.Text = html;
                        }
                    }
                    client.DownloadFile(url, fileurl);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());

            }
        }
    }
}
