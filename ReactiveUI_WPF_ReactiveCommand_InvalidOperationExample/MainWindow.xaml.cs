using ReactiveUI;
using System.Reactive.Disposables.Fluent;

namespace ReactiveUI_WPF_ReactiveCommand_InvalidOperationExample
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow
    {
        public MainWindow()
        {
            InitializeComponent();
            ViewModel = new ViewModel.MainWindowViewModel();

            this.WhenActivated(d =>
            {
                this.BindCommand(ViewModel, vm => vm.Command1, v => v.menuCommand1)
                    .DisposeWith(d);
                this.BindCommand(ViewModel, vm => vm.Command2, v => v.menuCommand2)
                    .DisposeWith(d);
            });
        }
    }
}