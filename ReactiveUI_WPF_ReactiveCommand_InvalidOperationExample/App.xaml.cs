using ReactiveUI.Builder;
using System.Windows;

namespace ReactiveUI_WPF_ReactiveCommand_InvalidOperationExample;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
         base.OnStartup(e);

        RxAppBuilder.CreateReactiveUIBuilder()
                    .WithWpf()
                    .WithViewsFromAssembly(typeof(App).Assembly)
                    .Build();
    }
}
