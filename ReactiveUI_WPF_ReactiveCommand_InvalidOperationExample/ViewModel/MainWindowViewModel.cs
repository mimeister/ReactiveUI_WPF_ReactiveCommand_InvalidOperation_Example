using ReactiveUI;
using System.Diagnostics;
using System.Reactive;

namespace ReactiveUI_WPF_ReactiveCommand_InvalidOperationExample.ViewModel;

public class MainWindowViewModel : ReactiveObject
{
    public ReactiveCommand<Unit, Unit> Command1 { get; init; }
    public ReactiveCommand<Unit, Unit> Command2 { get; init; }

    public MainWindowViewModel()
    {
        Command1 = ReactiveCommand.Create<Unit>(_ => Debug.WriteLine("Command1 executed")); // This will produce an InvalidOperationException.
        Command2 = ReactiveCommand.Create<Unit>(_ => Debug.WriteLine("Command2 executed")); // This won't. Buf if you move this line up, this one will produce the exception and the other one won't.

        /*
         * For further investigation: Place a breakpoint in ReactiveCommandBase.cs, line 143.
         *  - When clicking command2, execution will break in the main thread.
         *  - When clicking command1, execution will break in a different thread (probably from the thread pool) which will cause an exception,
         *    because UI is being accessed from a thread other than the main thread.
         */
    }
}
