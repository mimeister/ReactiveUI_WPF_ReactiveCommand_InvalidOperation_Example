# Example project to reproduce an issue with ReactiveCommand in ReactiveUI and WPF
To reproduce the issue:
 - Open the solution in VisualStudio.
 - Start debugging.
 - Click the two menu items.
 
 The first item will throw an `InvalidOperationException`, the second item won't.

Read `ViewModel/MainWindowViewModel.cs` for further explanation.