using HtmlAgilityPack; 
using Newtonsoft.Json; 
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab4
{
    public partial class Form1 : Form
    {
        // lưu trữ thông tin của 1 bộ phim
        public class Movie
        {
            public string Title { get; set; }                 
            public string PosterUrl { get; set; }              
            public string DetailUrl { get; set; }            
            public double StandardPrice { get; set; } = 65000; 
        }

        private List<Movie> danhSachPhim = new List<Movie>(); // Danh sách chứa toàn bộ phim cào được từ web
        private string jsonFilePath = "movies.json";          // Tên file JSON lưu trữ dữ liệu cục bộ
        private static readonly HttpClient httpClient = new HttpClient(); // Dùng chung 1 HttpClient để gửi request mạng

        public Form1()
        {
            InitializeComponent(); // Khởi tạo các thành phần giao diện từ file Designer

            // Bật giao thức bảo mật TLS 1.2 và TLS 1.3 (12288) để kết nối được với website HTTPS
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | (SecurityProtocolType)12288;

         
            if (!httpClient.DefaultRequestHeaders.Contains("User-Agent"))
            {
                httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
            }
        }

        
        private async void Form1_Load(object sender, EventArgs e) //trong quá trình load form =>xóa sạch các dữ liệu cũ nếu có
        {
            flpMovies.Controls.Clear(); 
            cbPhim.Items.Clear();       

           
            cbPhong.SelectedIndexChanged += cbPhong_SelectedIndexChanged;

            if (cbPhong.Items.Count > 0) cbPhong.SelectedIndex = 0; 

            try
            {
                await webViewChiTiet.EnsureCoreWebView2Async(null); 
            }
            catch { }
        }

       
        private void cbPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetDanhSachGhe(); 
        }

       
        private void ResetDanhSachGhe()
        {
            foreach (Control ctrl in grpGhe.Controls) 
            {
                if (ctrl is CheckBox chk) 
                {
                    chk.Checked = false;                 
                    chk.Enabled = true;                 
                    chk.BackColor = SystemColors.Control; 
                    chk.UseVisualStyleBackColor = true; 
                }
            }
        }

        // Dùng async cho nút lấy dữ liệu để chạy bất đồng bộ =>  giao diện không bị đơ khi tải mạng
        private async void btnCrawl_Click(object sender, EventArgs e)
        {
            btnCrawl.Enabled = false;  
            progressBar1.Value = 10;    
            danhSachPhim.Clear();       
            flpMovies.Controls.Clear(); 
            cbPhim.Items.Clear();       

            try
            {
                string url = "https://betacinemas.vn/phim.htm";
                string html = await httpClient.GetStringAsync(url); // Gửi HTTP GET request  từ server betacinema.vn tải mã nguồn HTML về dạng chuỗi
                progressBar1.Value = 40; 

                HtmlAgilityPack.HtmlDocument doc = new HtmlAgilityPack.HtmlDocument(); // Tạo đối tượng phân tích HTML
                doc.LoadHtml(html); 

               
                var movieNodes = doc.DocumentNode.SelectNodes("//div[contains(@class, 'film-info') or contains(@class, 'product-item')]");

                if (movieNodes != null && movieNodes.Count > 0) 
                {
                    int step = 50 / movieNodes.Count; 

                    foreach (var node in movieNodes) 
                    {
                        var titleNode = node.SelectSingleNode(".//h3/a"); 

                        
                        var allImgs = node.ParentNode?.SelectNodes(".//img");
                        HtmlNode imgNode = null;
                        if (allImgs != null)
                        {
                            foreach (var img in allImgs)
                            {
                                string s = img.GetAttributeValue("data-src", "") + img.GetAttributeValue("src", "");
                                if (!s.Contains("icon") && !s.Contains("logo") && !s.Contains("ticket"))
                                {
                                    imgNode = img; 
                                    break;
                                }
                            }
                        }

                        if (titleNode != null)
                        {
                            string title = WebUtility.HtmlDecode(titleNode.InnerText.Trim()); 
                            string href = titleNode.GetAttributeValue("href", ""); 
                            string detailUrl = href.StartsWith("http") ? href : "https://betacinemas.vn" + (href.StartsWith("/") ? "" : "/") + href; 

                            string rawImg = "";
                            if (imgNode != null)
                            {
                                rawImg = imgNode.GetAttributeValue("data-src", ""); 
                                if (string.IsNullOrWhiteSpace(rawImg) || rawImg.StartsWith("data:image"))
                                    rawImg = imgNode.GetAttributeValue("src", ""); 
                            }

                           
                            if (string.IsNullOrWhiteSpace(rawImg) || rawImg.Contains("icon") || rawImg.Contains("flag"))
                            {
                                try
                                {
                                    string detailHtml = await httpClient.GetStringAsync(detailUrl); 
                                    var detailDoc = new HtmlAgilityPack.HtmlDocument();
                                    detailDoc.LoadHtml(detailHtml);

                                    
                                    var metaImg = detailDoc.DocumentNode.SelectSingleNode("//meta[@property='og:image']");
                                    if (metaImg != null)
                                    {
                                        rawImg = metaImg.GetAttributeValue("content", "");
                                    }

                                    
                                    if (string.IsNullOrWhiteSpace(rawImg))
                                    {
                                        var detailImgs = detailDoc.DocumentNode.SelectNodes("//div[contains(@class,'pi-img-wrapper')]//img | //div[contains(@class,'film-details')]//img | //div[contains(@class,'content-page')]//img");
                                        if (detailImgs != null)
                                        {
                                            foreach (var dImg in detailImgs)
                                            {
                                                string src = dImg.GetAttributeValue("src", "");
                                                if (!string.IsNullOrWhiteSpace(src) && !src.Contains("flag") && !src.Contains("icon") && !src.Contains("logo"))
                                                {
                                                    rawImg = src;
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                }
                                catch { }
                            }

                            // Chuẩn hóa đường dẫn ảnh poster thành URL đầy đủ
                            string posterUrl = "";
                            if (!string.IsNullOrWhiteSpace(rawImg))
                            {
                                posterUrl = rawImg.StartsWith("http") ? rawImg : "https://betacinemas.vn" + (rawImg.StartsWith("/") ? "" : "/") + rawImg;
                            }

                            
                            if (!danhSachPhim.Exists(m => m.Title == title))
                            {
                                danhSachPhim.Add(new Movie
                                {
                                    Title = title,
                                    DetailUrl = detailUrl,
                                    PosterUrl = posterUrl
                                });
                            }
                        }
                        if (progressBar1.Value + step <= 90) progressBar1.Value += step; // Tăng dần thanh tiến trình
                    }
                }

                // Chuyển danh sách phim thành chuỗi JSON có định dạng thụt lề và ghi xuống file movies.json
                string jsonOutput = JsonConvert.SerializeObject(danhSachPhim, Formatting.Indented);
                File.WriteAllText(jsonFilePath, jsonOutput);

                progressBar1.Value = 100; 
                await HienThiDanhSachPhimAsync(); 
                MessageBox.Show($"Đã trích xuất  {danhSachPhim.Count} bộ phim !", "Hoàn tất");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy dữ liệu từ web: " + ex.Message, "Lỗi"); 
            }
            finally
            {
                btnCrawl.Enabled = true; 
                progressBar1.Value = 0;  
            }
        }

        
        private async Task HienThiDanhSachPhimAsync()
        {
            flpMovies.Controls.Clear();
            cbPhim.Items.Clear();

            foreach (var movie in danhSachPhim)
            {
                cbPhim.Items.Add(movie.Title);

                
                Panel pnlItem = new Panel
                {
                    Width = flpMovies.Width - 30,
                    Height = 110,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(5),
                    Cursor = Cursors.Hand 
                };

                
                PictureBox pic = new PictureBox
                {
                    Width = 75,
                    Height = 100,
                    Location = new Point(5, 5),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    BackColor = Color.Gainsboro
                };

                _ = TaiAnhTuUrlAsync(pic, movie.PosterUrl);

                
                Label lblTitle = new Label
                {
                    Text = movie.Title,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = Color.DarkBlue,
                    Location = new Point(90, 10),
                    AutoSize = true
                };

                
                Label lblUrl = new Label
                {
                    Text = movie.DetailUrl,
                    Font = new Font("Segoe UI", 8, FontStyle.Italic),
                    ForeColor = Color.Gray,
                    Location = new Point(90, 40),
                    Width = pnlItem.Width - 100
                };

                
                EventHandler openDetail = (s, e) =>
                {
                    if (webViewChiTiet.CoreWebView2 != null)
                    {
                        webViewChiTiet.CoreWebView2.Navigate(movie.DetailUrl); 
                    }
                    cbPhim.SelectedItem = movie.Title; 
                };

                
                pnlItem.Click += openDetail;
                pic.Click += openDetail;
                lblTitle.Click += openDetail;
                lblUrl.Click += openDetail;

                pnlItem.Controls.Add(pic);
                pnlItem.Controls.Add(lblTitle);
                pnlItem.Controls.Add(lblUrl);
                flpMovies.Controls.Add(pnlItem);
            }

            if (cbPhim.Items.Count > 0) cbPhim.SelectedIndex = 0; 
        }

        private async Task TaiAnhTuUrlAsync(PictureBox pic, string imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl)) return;
            try
            {
                byte[] imgBytes = await httpClient.GetByteArrayAsync(imageUrl); 
                using (MemoryStream ms = new MemoryStream(imgBytes)) 
                {
                    pic.Image = Image.FromStream(ms);
                }
            }
            catch
            {
                pic.Image = null;
            }
        }

        private void btnDatVe_Click(object sender, EventArgs e)
        {
            if (cbPhim.SelectedItem == null || string.IsNullOrWhiteSpace(txtTenKhach.Text))
            {
                MessageBox.Show("Vui lòng chọn phim và nhập tên khách hàng!", "Cảnh báo");
                return;
            }

            var selectedMovie = danhSachPhim[cbPhim.SelectedIndex]; 
            double giaChuan = selectedMovie.StandardPrice;         
            double tongTien = 0;                                    
            List<string> gheDaChon = new List<string>();            

            foreach (Control ctrl in grpGhe.Controls)
            {
                if (ctrl is CheckBox chk && chk.Checked && chk.Enabled)
                {
                    string tenGhe = chk.Text;
                    gheDaChon.Add(tenGhe);

                    if (tenGhe == "A1" || tenGhe == "A5" || tenGhe == "C1" || tenGhe == "C5")
                        tongTien += giaChuan * 0.25;
                    else if (tenGhe == "B2" || tenGhe == "B3" || tenGhe == "B4")
                        tongTien += giaChuan * 2.0;
                    else
                        tongTien += giaChuan;

                    chk.Enabled = false;              
                    chk.BackColor = Color.LightCoral; 
                }
            }

            
            if (gheDaChon.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 ghế!", "Cảnh báo");
                return;
            }

            string hoaDon = $"=== THÔNG TIN ĐẶT VÉ ===\n" +
                            $"Khách hàng: {txtTenKhach.Text.Trim()}\n" +
                            $"Phim: {selectedMovie.Title}\n" +
                            $"Phòng chiếu: {cbPhong.Text}\n" +
                            $"Ghế đã đặt: {string.Join(", ", gheDaChon)}\n" +
                            $"Tổng thanh toán: {tongTien:N0} VNĐ";

            MessageBox.Show(hoaDon, "Đặt vé thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtTenKhach.Clear(); 
        }
    }
}