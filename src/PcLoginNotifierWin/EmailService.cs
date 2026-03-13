using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System;
using System.IO;
using System.Linq;
using System.Threading;

public static class EmailService
{
    public static void SendAlert(string triggerReason, DateTime captureStartedAt)
    {
        try
        {
            // Load email settings from configuration
            var emailSettings = ConfigurationService.GetEmailSettings();

            if (string.IsNullOrWhiteSpace(emailSettings.senderEmail) ||
                string.IsNullOrWhiteSpace(emailSettings.appPassword) ||
                string.IsNullOrWhiteSpace(emailSettings.receiverEmail))
            {
                throw new Exception("Email settings are missing or invalid in appsettings.json.");
            }

            string userName = SystemInfoService.GetUserName();
            string machineName = SystemInfoService.GetMachineName();
            string currentTime = SystemInfoService.GetCurrentTime();
            string localIp = SystemInfoService.GetLocalIpAddress();

            string body =
                $"Computer access alert.\n\n" +
                $"Trigger: {triggerReason}\n" +
                $"User: {userName}\n" +
                $"Machine: {machineName}\n" +
                $"Time: {currentTime}\n" +
                $"Local IP: {localIp}";

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("PC Alert", emailSettings.senderEmail));
            message.To.Add(new MailboxAddress("Owner", emailSettings.receiverEmail));
            message.Subject = "Computer Access Alert";

            var textPart = new TextPart("plain")
            {
                Text = body
            };

            string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Capture", "CapturedImages");
            string imagePath = WaitForNewImage(imagesFolder, captureStartedAt, 15000);//

            // Wait for a new image to be created within 15 seconds
            using var fileStream = File.Open(imagePath, FileMode.Open, FileAccess.Read, FileShare.Read);

            // Create an attachment for the captured image
            var attachment = new MimePart("image", "jpeg")
            {
                Content = new MimeContent(fileStream), // Use the file stream directly without copying to memory
                ContentDisposition = new ContentDisposition(ContentDisposition.Attachment), // Set the content disposition to attachment
                ContentTransferEncoding = ContentEncoding.Base64, // Use Base64 encoding for the attachment
                FileName = Path.GetFileName(imagePath) // Set the filename for the attachment
            };

            var multipart = new Multipart("mixed"); // Create a multipart message to combine the text and the attachment
            multipart.Add(textPart); // Add the text part to the multipart message
            multipart.Add(attachment); // Add the image attachment to the multipart message

            message.Body = multipart; // Set the multipart message as the email body

            using var client = new SmtpClient(); // Create a new SMTP client
            client.Connect("smtp.gmail.com", 587, SecureSocketOptions.StartTls); // Connect to the Gmail SMTP server using STARTTLS for security
            client.Authenticate(emailSettings.senderEmail, emailSettings.appPassword);
            client.Send(message); // Send the email message
            client.Disconnect(true); // Disconnect from the SMTP server

            LogService.Write("Email sent.");
        }
        catch (Exception ex)
        {
            LogService.Write("Email send failed: " + ex.ToString());
            throw;
        }
    }

    // Waits for a new image file to appear in the specified folder that is newer than the given timestamp
    public static string WaitForNewImage(string folderPath, DateTime notBefore, int timeoutMs = 15000)
    {
        if (!Directory.Exists(folderPath))
            throw new DirectoryNotFoundException("Images folder not found: " + folderPath);

        DateTime start = DateTime.Now;

        while ((DateTime.Now - start).TotalMilliseconds < timeoutMs) // Loop until timeout is reached
        {
            var latestFile = new DirectoryInfo(folderPath) // Get the latest JPG file in the folder
                .GetFiles("*.jpg") // Filter for JPG files
                .OrderByDescending(f => f.LastWriteTime) // Order by last write time descending to get the newest file first
                .FirstOrDefault(); // Get the most recent file or null if no files are found

            if (latestFile != null)
            {
                LogService.Write($"Latest image found: {latestFile.FullName}, LastWriteTime={latestFile.LastWriteTime:yyyy-MM-dd HH:mm:ss}");

                if (latestFile.LastWriteTime >= notBefore.AddSeconds(-1)) // Check if the file was created after the capture started (with a 1-second buffer)
                {
                    return latestFile.FullName;
                }
            }

            Thread.Sleep(500);
        }

        throw new FileNotFoundException("No new JPG file was created in time.");
    }
}