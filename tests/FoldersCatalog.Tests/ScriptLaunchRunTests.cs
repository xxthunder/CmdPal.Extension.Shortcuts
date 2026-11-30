using FoldersCatalog;

namespace FoldersCatalog.Tests;

/// <summary>Runs real <c>.ps1</c> files through <see cref="ScriptLaunch"/>, headless, with stdin closed.</summary>
public sealed class ScriptLaunchRunTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "cps-run-" + Guid.NewGuid().ToString("N"));

    public ScriptLaunchRunTests() => Directory.CreateDirectory(_root);

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private (string Path, string Folder) Script(string fileName, string body, string folderName = "scripts")
    {
        var folder = Path.Combine(_root, folderName);
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, fileName);
        File.WriteAllText(path, body);
        return (path, folder);
    }

    private static (int ExitCode, string Output) Run(string path, string arguments = "") =>
        ScriptRunner.Run(ScriptLaunch.For(path, arguments));

    [PwshFact]
    public void Ps1_ExitNonZero_NamesTheCode()
    {
        var (path, _) = Script("fail.ps1", "exit 3");

        var (code, output) = Run(path);

        Assert.Equal(3, code);
        Assert.Contains("fail.ps1 exited with code 3.", output);
    }

    [PwshFact]
    public void Ps1_Throws_CountsAsFailure()
    {
        var (path, _) = Script("fail.ps1", "throw 'boom'");

        var (code, output) = Run(path);

        Assert.Equal(1, code);
        Assert.Contains("boom", output);
        Assert.Contains("fail.ps1 exited with code 1.", output);
    }

    [PwshFact]
    public void Ps1_ExitZero_NoMessage()
    {
        var (path, _) = Script("good.ps1", "'ok'");

        var (code, output) = Run(path);

        Assert.Equal(0, code);
        Assert.Contains("ok", output);
        Assert.DoesNotContain("exited with code", output);
    }

    [PwshFact]
    public void Ps1_CommentInArguments_ExitsZero()
    {
        var (path, _) = Script("good.ps1", "'ok'");

        var (code, output) = Run(path, "x #123");

        Assert.Equal(0, code);
        Assert.Contains("ok", output);
        Assert.DoesNotContain("exited with code", output);
    }

    [PwshFact]
    public void Ps1_NonTerminatingError_ExitsZero()
    {
        var (path, _) = Script("soft.ps1", "Write-Error 'soft'; 'after'");

        var (code, output) = Run(path);

        Assert.Equal(0, code);
        Assert.Contains("after", output);
        Assert.DoesNotContain("exited with code", output);
    }

    [PwshFact]
    public void Ps1_Arguments_ArriveAsPowerShellParses()
    {
        var (path, _) = Script("args.ps1", "param($Name, $Rest) \"[$Name][$Rest][$($args.Count)]\"");

        var (code, output) = Run(path, "-Name x \"a b\"");

        Assert.Equal(0, code);
        Assert.Contains("[x][a b][0]", output);
    }

    [PwshFact]
    public void Ps1_PathWithSpecialCharacters_Runs()
    {
        var (path, _) = Script("it's $x.ps1", "exit 2", "a b & 'c' $d");

        var (code, output) = Run(path);

        Assert.Equal(2, code);
        Assert.Contains("it's $x.ps1 exited with code 2.", output);
    }

    [PwshFact]
    public void Ps1_RunsInItsFolder()
    {
        var (path, folder) = Script("where.ps1", "(Get-Location).Path");

        var (code, output) = Run(path);

        Assert.Equal(0, code);
        Assert.Contains(folder, output);
    }

    [PwshFact]
    public void Ps1_NativeFailureThenNormalEnd_ExitsZero()
    {
        var (path, _) = Script("native.ps1", "& pwsh -NoProfile -Command 'exit 5'; 'done'");

        var (code, output) = Run(path);

        Assert.Equal(0, code);
        Assert.Contains("done", output);
        Assert.DoesNotContain("exited with code", output);
    }

    [PwshFact]
    public void Ps1_UnparsableArguments_CountAsFailure()
    {
        var (path, _) = Script("fail.ps1", "'ran'");

        var (code, output) = Run(path, "\"unbalanced");

        Assert.Equal(1, code);
        Assert.Contains("fail.ps1 exited with code 1.", output);
    }

    [PwshFact]
    public void Ps1_TypographicQuoteInName_Runs()
    {
        var (path, _) = Script("it\u2019s.ps1", "exit 2");

        var (code, output) = Run(path);

        Assert.Equal(2, code);
        // pwsh on Windows writes redirected stdout in the OEM code page, which maps U+2019 to an apostrophe.
        Assert.Contains("s.ps1 exited with code 2.", output);
    }

    private (string Path, string Folder) Batch(string fileName, string[] lines, string folderName = "scripts") =>
        Script(fileName, string.Join("\r\n", lines) + "\r\n", folderName);

    [WindowsFact]
    public void Bat_ExitNonZero_NamesTheCode()
    {
        var (path, _) = Batch("fail.bat", ["@exit /b 3"]);

        var (_, output) = Run(path);

        Assert.Contains("fail.bat exited with code 3.", output);
    }

    [WindowsFact]
    public void Cmd_ExitNonZero_NamesTheCode()
    {
        var (path, _) = Batch("fail.cmd", ["@exit /b 3"]);

        var (_, output) = Run(path);

        Assert.Contains("fail.cmd exited with code 3.", output);
    }

    [WindowsFact]
    public void Bat_LastCommandFails_NamesTheCode()
    {
        var (path, _) = Batch("fail.bat", ["@echo off", "@cmd /c exit 4"]);

        var (_, output) = Run(path);

        Assert.Contains("fail.bat exited with code 4.", output);
    }

    [WindowsFact]
    public void Bat_ExitZero_NoMessage()
    {
        var (path, _) = Batch("good.bat", ["@echo ok"]);

        var (code, output) = Run(path);

        Assert.Equal(0, code);
        Assert.Contains("ok", output);
        Assert.DoesNotContain("exited with code", output);
    }

    [WindowsFact]
    public void Bat_PathWithSpecialCharacters_Runs()
    {
        var (path, _) = Batch("x & (y).cmd", ["@exit /b 2"], "a b & (c)");

        var (_, output) = Run(path);

        Assert.Contains("x & (y).cmd exited with code 2.", output);
    }

    [WindowsFact]
    public void Bat_Arguments_Verbatim()
    {
        var (path, _) = Batch("args.bat", ["@echo [%~1][%~2]"]);

        var (code, output) = Run(path, "one \"two three\"");

        Assert.Equal(0, code);
        Assert.Contains("[one][two three]", output);
    }

    [WindowsFact]
    public void Bat_ExclamationMark_ArrivesVerbatim()
    {
        var (path, _) = Batch("bang!.bat", ["@echo [%~1]", "@exit /b 2"], "a!b");

        var (_, output) = Run(path, "hi!");

        Assert.Contains("[hi!]", output);
        Assert.Contains("bang!.bat exited with code 2.", output);
    }
}
