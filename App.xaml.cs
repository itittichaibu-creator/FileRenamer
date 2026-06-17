using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Windows;

namespace FileRenamer;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        this.DispatcherUnhandledException += App_DispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
    }

    private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
    {
        MessageBox.Show("UI Crash:\n" + e.Exception.Message + "\n" + e.Exception.StackTrace, "Fatal Error", MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }

    private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
        {
            MessageBox.Show("Background Crash:\n" + ex.Message + "\n" + ex.StackTrace, "Fatal Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}

