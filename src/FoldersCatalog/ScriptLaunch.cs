namespace FoldersCatalog;

/// <summary>How to start a script as a process: the program, its argument line, and the folder to run in.</summary>
public sealed record LaunchSpec(string FileName, string Arguments, string WorkingDirectory);

/// <summary>Describes how a <c>.ps1</c>, <c>.bat</c> or <c>.cmd</c> file runs, with arguments from the user.</summary>
public static class ScriptLaunch
{
    /// <summary>True for a <c>.ps1</c>, <c>.bat</c> or <c>.cmd</c> path, ignoring case.</summary>
    public static bool IsScript(string path) => Kind(path) is not null;

    /// <summary>
    /// The process call for a script; the working directory is the script's folder. Throws for a
    /// path that is not a script. A <c>.ps1</c> runs as <c>pwsh -Command</c> with one command text:
    /// it calls the script with the trimmed arguments verbatim, and on a non-zero exit code (or a
    /// terminating error) names the code and, when a person is at the console, waits for a key so
    /// the window stays open. A <c>.bat</c> or <c>.cmd</c> runs through <c>cmd.exe /s /c</c> with
    /// the path quoted and the trimmed arguments verbatim, followed by a failure tail (see
    /// <see cref="BatchFailureTail"/>).
    /// </summary>
    public static LaunchSpec For(string path, string arguments)
    {
        var kind = Kind(path) ?? throw new ArgumentException($"Not a script: {path}", nameof(path));
        var tail = string.IsNullOrWhiteSpace(arguments) ? "" : " " + arguments.Trim();
        var folder = Path.GetDirectoryName(path) ?? "";

        return kind == ".ps1"
            ? new LaunchSpec("pwsh", "-ExecutionPolicy Bypass -Command " + QuoteArgument(PowerShellCommand(path, tail)), folder)
            : new LaunchSpec("cmd.exe", $"/s /c \"\"{path}\"{tail}{BatchFailureTail(Path.GetFileName(path), tail.Length > 0)}\"", folder);
    }

    /// <summary>
    /// The cmd text after the script call: it reads the exit code at run time (<c>call set
    /// CPS_EXIT=%^errorlevel%</c>; a plain <c>%errorlevel%</c> would expand while the line is
    /// parsed, before the script runs), keeps the file name in an environment variable, and starts
    /// a nested <c>cmd /v:on</c> that prints "name exited with code n." and pauses when the code is
    /// not 0 (negative codes included). Delayed expansion is on only in the nested cmd, so the
    /// outer line that holds the user's path and arguments keeps <c>!</c> verbatim, and
    /// <c>&amp; ( ) ^</c> in the file name need no escaping. Without arguments, the first <c>&amp;</c>
    /// follows the closing quote directly, so no space trails the path.
    /// </summary>
    private static string BatchFailureTail(string name, bool hasArguments) =>
        (hasArguments ? " " : "") + "& call set CPS_EXIT=%^errorlevel%& set \"CPS_NAME=" + name + "\""
        + " & cmd /d /v:on /c \"if !CPS_EXIT! neq 0 (echo(!CPS_NAME! exited with code !CPS_EXIT!.& pause)\"";

    /// <summary>
    /// The PowerShell command text that runs the script and reports a failure. <c>$ok = $?</c> sits on
    /// its own line in the scriptblock text, so a <c>#</c> in the arguments cannot comment it out.
    /// </summary>
    private static string PowerShellCommand(string path, string tail)
    {
        var name = Path.GetFileName(path);
        return "$global:LASTEXITCODE = 0; "
            + $"try {{ $call = [scriptblock]::Create({Literal($"& {Literal(path)}{tail}\n$ok = $?")}); . $call; $code = if ($ok) {{ 0 }} elseif ($LASTEXITCODE -ne 0) {{ $LASTEXITCODE }} else {{ 1 }} }} catch {{ Write-Host ($_ | Out-String); $code = 1 }}; "
            + "if ($code -ne 0) { "
            + $"Write-Host ({Literal(name)} + ' exited with code ' + $code + '.'); "
            + "if (-not [Console]::IsInputRedirected) { Write-Host 'Press any key to close.'; $null = [Console]::ReadKey($true) } "
            + "}; exit $code";
    }

    /// <summary>
    /// A PowerShell single-quoted literal: the text in <c>'</c>, each single-quote character doubled.
    /// PowerShell treats <c>'</c> and the typographic U+2018 to U+201B as single quotes.
    /// </summary>
    private static string Literal(string text)
    {
        var sb = new System.Text.StringBuilder("'");
        foreach (var c in text)
        {
            sb.Append(c);
            if (c is '\'' or '\u2018' or '\u2019' or '\u201A' or '\u201B') sb.Append(c);
        }
        return sb.Append('\'').ToString();
    }

    /// <summary>
    /// Quotes text as one Windows argv token by the <c>CommandLineToArgvW</c> rules that .NET and
    /// pwsh read: wrap in <c>"</c>, write each <c>"</c> as <c>\"</c>, and double the backslashes
    /// that precede a <c>"</c> or the closing quote.
    /// </summary>
    private static string QuoteArgument(string text)
    {
        var sb = new System.Text.StringBuilder("\"");
        var backslashes = 0;
        foreach (var c in text)
        {
            if (c == '\\') { backslashes++; continue; }
            if (c == '"') sb.Append('\\', backslashes * 2 + 1).Append('"');
            else sb.Append('\\', backslashes).Append(c);
            backslashes = 0;
        }
        return sb.Append('\\', backslashes * 2).Append('"').ToString();
    }

    private static string? Kind(string path)
    {
        var ext = Path.GetExtension(path).ToLowerInvariant();
        return ext is ".ps1" or ".bat" or ".cmd" ? ext : null;
    }
}
