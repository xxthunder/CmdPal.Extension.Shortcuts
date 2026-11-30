using System.Diagnostics;
using System.Text;
using FoldersCatalog;

namespace FoldersCatalog.Tests;

/// <summary>Starts a <see cref="LaunchSpec"/> headless and captures what it prints.</summary>
internal static class ScriptRunner
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(60);

    /// <summary>
    /// Runs the spec with stdin closed at once, stdout and stderr merged, in the spec's working
    /// directory. Kills the process tree and fails the test after 60 s.
    /// </summary>
    internal static (int ExitCode, string Output) Run(LaunchSpec spec)
    {
        var info = new ProcessStartInfo(spec.FileName, spec.Arguments)
        {
            UseShellExecute = false,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            WorkingDirectory = spec.WorkingDirectory,
        };

        var output = new StringBuilder();
        var gate = new object();
        void Collect(object? _, DataReceivedEventArgs e)
        {
            if (e.Data is null)
            {
                return;
            }

            lock (gate)
            {
                output.AppendLine(e.Data);
            }
        }

        using var process = new Process { StartInfo = info };
        process.OutputDataReceived += Collect;
        process.ErrorDataReceived += Collect;
        process.Start();
        process.StandardInput.Close();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        if (!process.WaitForExit(Timeout))
        {
            process.Kill(entireProcessTree: true);
            process.WaitForExit();
            string partial;
            lock (gate)
            {
                partial = output.ToString();
            }

            Assert.Fail($"Script did not exit within {Timeout.TotalSeconds} s. Output so far:\n{partial}");
        }

        process.WaitForExit();
        lock (gate)
        {
            return (process.ExitCode, output.ToString());
        }
    }
}
