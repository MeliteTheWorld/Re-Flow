using System.Text;
using System.Windows;
using ReFlow.Services;

namespace ReFlow
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // Register cp866 and other code page encodings for .NET 8
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            ThemeService.ApplyTheme(new ConfigService().LoadSettings().Theme);
            base.OnStartup(e);
        }
    }
}
