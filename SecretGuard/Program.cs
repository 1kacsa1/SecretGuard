using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace SecretGuard
{
    class Program
    {
        static readonly Dictionary<string, Regex> SecretPatterns = new()
        {
            { "Discord Token", new Regex(@"[MN][A-Za-z\d]{23}\.[\w-]{6}\.[\w-]{27}", RegexOptions.Compiled) },
            { "Discord Webhook", new Regex(@"https://discord(?:app)?\.com/api/webhooks/\d+/[\w-]+", RegexOptions.Compiled) },
            { "Generic API Key", new Regex(@"(?i)(api[_-]?key|secret|token|password)\s*[:=]\s*['""][A-Za-z0-9_\-\.]{12,}['""]", RegexOptions.Compiled) },
            { "AWS Access Key", new Regex(@"AKIA[0-9A-Z]{16}", RegexOptions.Compiled) },
            { "GitHub Token", new Regex(@"gh[pousr]_[A-Za-z0-9_]{36}", RegexOptions.Compiled) },
            { "Private Key Block", new Regex(@"-----BEGIN (RSA |EC |OPENSSH )?PRIVATE KEY-----", RegexOptions.Compiled) }
        };

        static readonly HashSet<string> IgnoredDirs = new(StringComparer.OrdinalIgnoreCase)
        {
            ".git", "bin", "obj", "node_modules", ".vs"
        };

        static readonly HashSet<string> IgnoredExts = new(StringComparer.OrdinalIgnoreCase)
        {
            ".exe", ".dll", ".png", ".jpg", ".jpeg", ".gif", ".zip", ".rar", ".pdf", ".pdb"
        };

        static void Main(string[] args)
        {
            Console.Title = "SecretGuard";
            string targetPath = args.Length > 0 ? args[0] : Directory.GetCurrentDirectory();

            if (!Directory.Exists(targetPath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[ERROR] Directory not found: {targetPath}");
                Console.ResetColor();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[SecretGuard] Scanning: {Path.GetFullPath(targetPath)}\n");
            Console.ResetColor();

            int findings = 0;

            foreach (string file in EnumerateSafeFiles(targetPath))
            {
                try
                {
                    string[] lines = File.ReadAllLines(file);
                    for (int i = 0; i < lines.Length; i++)
                    {
                        foreach (var pattern in SecretPatterns)
                        {
                            if (pattern.Value.IsMatch(lines[i]))
                            {
                                findings++;
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.Write($"[FOUND] {pattern.Key} ");
                                Console.ResetColor();
                                Console.WriteLine($"-> {Path.GetRelativePath(targetPath, file)} (Line {i + 1})");
                            }
                        }
                    }
                }
                catch
                {
                }
            }

            Console.WriteLine();
            if (findings == 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("[OK] No exposed secrets detected.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"[DONE] Total potential secrets found: {findings}");
            }
            Console.ResetColor();
        }

        static IEnumerable<string> EnumerateSafeFiles(string rootDir)
        {
            var stack = new Stack<string>();
            stack.Push(rootDir);

            while (stack.Count > 0)
            {
                string current = stack.Pop();
                string[] subDirs;
                try { subDirs = Directory.GetDirectories(current); }
                catch { continue; }

                foreach (string dir in subDirs)
                {
                    if (!IgnoredDirs.Contains(Path.GetFileName(dir)))
                        stack.Push(dir);
                }

                string[] files;
                try { files = Directory.GetFiles(current); }
                catch { continue; }

                foreach (string file in files)
                {
                    if (!IgnoredExts.Contains(Path.GetExtension(file)))
                        yield return file;
                }
            }
        }
    }
}