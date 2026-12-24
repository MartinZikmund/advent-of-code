using Uno.Storage;
using Uno.UI.Hosting;

namespace AdventOfCode.iOS;
public class EntryPoint
{
    // This is the main entry point of the application.
    public static void Main(string[] args)
    {
        // Uno 7 stores settings in a different place on iOS; bring over what older versions saved.
        try
        {
            ApplicationDataMigrator.MigrateSettings();
        }
        catch (IOException)
        {
            // The old values stay where they are, so the next launch tries again.
        }

        var host = UnoPlatformHostBuilder.Create()
            .App(() => new App())
            .UseAppleUIKit()
            .Build();

        host.Run();
    }
}
