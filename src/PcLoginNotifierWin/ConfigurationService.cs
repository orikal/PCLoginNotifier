using Microsoft.Extensions.Configuration;
using System;
using System.IO;

public static class ConfigurationService
{
    private static IConfigurationRoot _configuration;
    // Static constructor to initialize the configuration when the class is first accessed
    static ConfigurationService()
    {
        _configuration = new ConfigurationBuilder() // Create a new configuration builder
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory) // Set the base path to the application's base directory
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true) // Add the appsettings.json file to the configuration, making it required and enabling reload on change
            .Build(); // Build the configuration
    }

    // Method to retrieve email settings from the configuration
    public static EmailSettings GetEmailSettings()
    {
        var emailSettings = new EmailSettings(); // Create a new instance of the EmailSettings class
        _configuration.GetSection("EmailSettings").Bind(emailSettings); // Bind the "EmailSettings" section of the configuration to the emailSettings object
        return emailSettings; // Return the populated emailSettings object
    }
}