using System;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace NesneTespitProjesi
{
    public partial class Form1 : Form
    {
        private Mat originalImage; // Orijinal resim

        public Form1()
        {
            InitializeComponent();
        }

        // 📂 Button1 - Resim Seç
        private void btnResimSec_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                originalImage = Cv2.ImRead(openFileDialog.FileName);
                pictureBox1.Image = System.Drawing.Image.FromFile(openFileDialog.FileName);
            }
        }

        // 🔍 Button2 - Nesneleri Tespit Et
        private void btnNesneTespit_Click(object sender, EventArgs e)
        {
            if (originalImage == null)
            {
                MessageBox.Show("Lütfen önce bir resim seçin!");
                return;
            }

            // 1️⃣ Gri tonlamaya çevir
            Mat gray = new Mat();
            Cv2.CvtColor(originalImage, gray, ColorConversionCodes.BGR2GRAY);

            // 2️⃣ Gürültü azalt
            Cv2.GaussianBlur(gray, gray, new OpenCvSharp.Size(5, 5), 0);

            // 3️⃣ Kenar tespiti
            Mat edges = new Mat();
            Cv2.Canny(gray, edges, 50, 150);

            // 4️⃣ Konturları bul
            Cv2.FindContours(edges, out OpenCvSharp.Point[][] contours, out HierarchyIndex[] hierarchy,
                             RetrievalModes.External, ContourApproximationModes.ApproxSimple);

            // 5️⃣ Orijinal resmin bir kopyasını oluştur
            Mat result = originalImage.Clone();

            // 6️⃣ Konturların etrafına dikdörtgen çiz
            foreach (var contour in contours)
            {
                var rect = Cv2.BoundingRect(contour);
                Cv2.Rectangle(result, rect, new Scalar(0, 0, 255), 2);
            }

            // 7️⃣ Sonucu PictureBox2'ye göster
            pictureBox2.Image = BitmapConverter.ToBitmap(result);
        }
    }
}
