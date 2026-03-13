using OpenCvSharp;
using OpenCvSharp.Extensions;
using System.Drawing;

namespace AutoPhotoApp;

public partial class Form1 : Form
{
    private readonly string saveFolder;

    public Form1()
    {
        InitializeComponent();
        saveFolder = Path.Combine(Application.StartupPath, "CapturedImages");
    }

    private void Form1_Shown(object? sender, EventArgs e)
    {
        CaptureAndDisplayImage();
    }

    private void CaptureAndDisplayImage()
    {
        try
        {
            Application.DoEvents();

            if (!Directory.Exists(saveFolder))
            {
                Directory.CreateDirectory(saveFolder);
            }

            using var camera = new VideoCapture(0);

            if (!camera.IsOpened())
            {
                MessageBox.Show("Camera could not be opened.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Allow the camera to warm up
            Thread.Sleep(500);

            using var frame = new Mat();
            camera.Read(frame);

            if (frame.Empty())
            {
                MessageBox.Show("No image received from the camera.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string fileName = $"image_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";
            string fullPath = Path.Combine(saveFolder, fileName);

            Cv2.ImWrite(fullPath, frame);

            Bitmap bitmap = BitmapConverter.ToBitmap(frame);

            var oldImage = picturePreview.Image;
            picturePreview.Image = bitmap;
            oldImage?.Dispose();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Close();
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        picturePreview.Image?.Dispose();
        base.OnFormClosing(e);
    }
}