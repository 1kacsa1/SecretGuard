# SecretGuard

A lightweight, beginner-friendly **C# (.NET) CLI secret scanner** designed to catch accidentally exposed API keys, tokens, webhooks, and private key blocks in local directories before code is pushed to GitHub.

Built with a practical security-first workflow in mind—especially useful for small repositories, bots, scripts, and game server configurations (such as configs where secrets can easily slip in).

---

## Table of Contents

- [Features](#features)
- [How It Works](#how-it-works)
- [Project Structure](#project-structure)
- [Requirements](#requirements)
- [Installation & Building](#installation--building)
  - [Visual Studio](#visual-studio)
  - [.NET CLI](#net-cli)
- [Usage](#usage)
  - [Command Prompt (CMD)](#command-prompt-cmd)
  - [PowerShell](#powershell)
  - [Example Outputs](#example-outputs)
- [Detection Rules & Exclusions](#detection-rules--exclusions)
  - [Supported Patterns](#supported-patterns)
  - [Ignored Directories](#ignored-directories)
  - [Ignored File Extensions](#ignored-file-extensions)
- [Troubleshooting](#troubleshooting)
- [Roadmap](#roadmap)
- [Feedback & Bug Reports](#feedback--bug-reports)
- [Security & Scope Notice](#security--scope-notice)
- [License](#license)

---

## Features

- **Recursive directory scanning:** Traverses a target folder and its subdirectories using a stack-based file enumerator.
- **Regex-based secret detection:** Flags common credential formats line by line with relative paths and 1-based line numbers.
- **Noise filtering:** Skips common build/dependency folders and binary/media extensions to keep scans fast.
- **Color-coded CLI output:** Uses clear console colors (`Cyan`, `Red`, `Yellow`, `Green`) for quick triage.
- **Safe read handling:** Wraps file and directory enumeration in `try/catch` blocks so locked or unreadable files do not crash the scan.

---

## How It Works

1. **Target resolution:** Reads the first CLI argument (`args[0]`) as the scan path; if omitted, falls back to `Directory.GetCurrentDirectory()`.
2. **Validation:** Verifies that the target directory exists. If not, prints `[ERROR]` and exits.
3. **Filtered traversal:** Walks subdirectories while skipping `IgnoredDirs` and yields files whose extensions are not in `IgnoredExts`.
4. **Line-by-line inspection:** Reads each file with `File.ReadAllLines` and tests every line against compiled `Regex` rules in `SecretPatterns`.
5. **Summary:** Prints every match as `[FOUND] <Rule Name> -> <relative\path> (Line N)` and finishes with either `[OK] No exposed secrets detected.` or `[DONE] Total potential secrets found: <count>`.

---

## Project Structure

```text
SecretGuard/
├── Program.cs          # Patterns, ignore lists, directory traversal, CLI & reporting logic
├── SecretGuard.csproj  # .NET console project configuration
└── README.md           # Project documentation
