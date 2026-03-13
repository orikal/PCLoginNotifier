namespace AutoPhotoApp;

// Partial class for the main application window
partial class Form1
{
    // Container for UI components
    private System.ComponentModel.IContainer? components = null;

    // UI controls
    private PictureBox picturePreview = null!;

    // Releases resources used by the form
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose(); // Dispose UI components
        }

        base.Dispose(disposing);
    }

    // Initializes all UI controls and layout
    private void InitializeComponent()
    {
        picturePreview = new PictureBox();
        ((System.ComponentModel.ISupportInitialize)picturePreview).BeginInit();
        SuspendLayout();

        // Hide the form UI completely
        ShowInTaskbar = false;          // Do not show in taskbar
        FormBorderStyle = FormBorderStyle.None; // Remove window frame
        WindowState = FormWindowState.Minimized; // Start minimized
        Opacity = 0;                    // Make window invisible
        
        // PictureBox - displays the captured image
        picturePreview.BorderStyle = BorderStyle.FixedSingle;
        picturePreview.Location = new Point(12, 12);
        picturePreview.Name = "picturePreview";
        picturePreview.Size = new Size(760, 380);
        picturePreview.SizeMode = PictureBoxSizeMode.Zoom;
        picturePreview.TabIndex = 0;
        picturePreview.TabStop = false;

        // Main form configuration
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(0, 0);

        // Add controls to the form
        Controls.Add(picturePreview);

        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Auto Photo App";

        // Triggered when the form becomes visible
        Shown += Form1_Shown;

        ((System.ComponentModel.ISupportInitialize)picturePreview).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}