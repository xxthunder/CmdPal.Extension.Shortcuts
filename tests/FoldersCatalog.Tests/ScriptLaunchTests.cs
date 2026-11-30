using FoldersCatalog;

namespace FoldersCatalog.Tests;

public sealed class ScriptLaunchTests
{
    private static string Dir() => Path.Combine(Path.GetTempPath(), "cps-script-launch");

    private static string In(string folder, string file) => Path.Combine(folder, file);

    [Theory]
    [InlineData("x.ps1")]
    [InlineData("x.bat")]
    [InlineData("x.cmd")]
    [InlineData("X.PS1")]
    [InlineData("X.Bat")]
    public void IsScript_ScriptExtensions_True(string path) =>
        Assert.True(ScriptLaunch.IsScript(path));

    [Theory]
    [InlineData("x.url")]
    [InlineData("x.lnk")]
    [InlineData("x.exe")]
    [InlineData("x.txt")]
    [InlineData("x")]
    public void IsScript_OtherFiles_False(string path) =>
        Assert.False(ScriptLaunch.IsScript(path));

    [Fact]
    public void For_Ps1_RunsPwshCommandInItsFolder()
    {
        var path = In(Dir(), "px-proxy.ps1");

        var spec = ScriptLaunch.For(path, "stop");

        Assert.Equal("pwsh", spec.FileName);
        Assert.StartsWith("-ExecutionPolicy Bypass -Command \"", spec.Arguments);
        Assert.DoesNotContain("-File", spec.Arguments);
        Assert.Contains("[Console]::ReadKey", spec.Arguments);
        Assert.Contains("IsInputRedirected", spec.Arguments);
        Assert.DoesNotContain("-NoProfile", spec.Arguments);
        Assert.DoesNotContain("cmd", spec.Arguments);
        Assert.Equal(Path.GetDirectoryName(path), spec.WorkingDirectory);
    }

    [Fact]
    public void For_Bat_RunsCmdInItsFolder()
    {
        var path = In(Dir(), "px-proxy.bat");

        var spec = ScriptLaunch.For(path, "stop");

        Assert.Equal("cmd.exe", spec.FileName);
        Assert.StartsWith($"/s /c \"\"{path}\" stop", spec.Arguments);
        Assert.Equal(Path.GetDirectoryName(path), spec.WorkingDirectory);
    }

    [Fact]
    public void For_Cmd_RunsCmd()
    {
        var path = In(Dir(), "px-proxy.cmd");

        var spec = ScriptLaunch.For(path, "stop");

        Assert.Equal("cmd.exe", spec.FileName);
        Assert.StartsWith($"/s /c \"\"{path}\" stop", spec.Arguments);
        Assert.Equal(Path.GetDirectoryName(path), spec.WorkingDirectory);
    }

    [Theory]
    [InlineData("x.bat", "")]
    [InlineData("x.bat", "   ")]
    public void For_EmptyArguments_NoTrailingSpace(string file, string arguments)
    {
        var path = In(Dir(), file);

        var spec = ScriptLaunch.For(path, arguments);

        Assert.StartsWith($"/s /c \"\"{path}\"", spec.Arguments);
        Assert.False(spec.Arguments.StartsWith($"/s /c \"\"{path}\" ", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("x.bat", "stop")]
    [InlineData("x.cmd", "stop")]
    [InlineData("x.bat", "")]
    [InlineData("x.cmd", "   ")]
    public void For_BatchFile_WaitsWithPauseAndNeedsNoDelayedExpansion(string file, string arguments)
    {
        var spec = ScriptLaunch.For(In(Dir(), file), arguments);

        Assert.Equal("cmd.exe", spec.FileName);
        Assert.Contains("pause", spec.Arguments);
        // The script itself runs in the outer cmd without delayed expansion; only a nested
        // failure-message cmd may use /v:on (it reads env vars, not the script's path or arguments).
        Assert.StartsWith("/s /c \"\"", spec.Arguments);
    }

    [Theory]
    [InlineData("x.bat", "stop")]
    [InlineData("x.cmd", "stop")]
    [InlineData("x.bat", "")]
    [InlineData("x.cmd", "")]
    public void For_BatchFile_ReadsTheExitCodeWithoutTrailingSpace(string name, string args)
    {
        var spec = ScriptLaunch.For(In(Dir(), name), args);

        Assert.Contains("CPS_EXIT=%^errorlevel%&", spec.Arguments);
    }

    [Fact]
    public void For_ArgumentsAreVerbatim()
    {
        var path = In(Dir(), "x.bat");
        const string args = "start \"a b\" --x";

        var spec = ScriptLaunch.For(path, args);

        Assert.Contains($"\"{path}\" {args}", spec.Arguments);
    }

    [Fact]
    public void For_PathWithSpacesAndAmpersand_IsQuoted()
    {
        var path = In(Path.Combine(Dir(), "a b & (c)"), "x.bat");

        var spec = ScriptLaunch.For(path, "go");

        Assert.Contains($"\"{path}\" go", spec.Arguments);
        Assert.Equal(Path.GetDirectoryName(path), spec.WorkingDirectory);
    }

    [Fact]
    public void For_UpperCaseExtension_IsAScript()
    {
        var spec = ScriptLaunch.For(In(Dir(), "X.PS1"), "");

        Assert.Equal("pwsh", spec.FileName);
    }

    [Fact]
    public void For_NotAScript_Throws() =>
        Assert.Throws<ArgumentException>(() => ScriptLaunch.For(In(Dir(), "x.url"), "stop"));
}
