# C# .NET 10 – My C# Programming Playground

A programming project with NUnit unit testing designed to master core programming concepts in C# and .NET 10.

## Overview

- Developed using Notepad++ and the NppExec plugin to run .NET.
This drastically reduces memory usage on Windows 11 systems with limited available RAM.

> Important note: Applicable only to Notepad++; to avoid issues before running Execute NppExec Script... (F6),
> select a specific file; for example, `README.md`; to focus on the `csharp` root directory.
> This also tells NppExec which value to assign to `CURRENT_DIRECTORY`,
> which is later used in `cd $(CURRENT_DIRECTORY)`.
> Therefore, to switch `CURRENT_DIRECTORY` to another folder (such as find_the_odd_int),
> you only need to open a single file inside it.
> 
> To check, 
> Go to Plugins > NppExec > Execute NppExec Script... or (F6)
> Run `cd $(CURRENT_DIRECTORY)` and see which directory appears in the NppExec Console output.

### 1. To run a debug file,

- Plugins > NppExec > Execute NppExec Script... (F6)

Script:
```
// Save the current document automatically
npp_save

// Change the directory to the current file's folder
cd $(CURRENT_DIRECTORY)

// Run the single C# file directly using .NET
dotnet run --file debug.cs
```

### 2. To perform unit testing,

- Plugins > NppExec > Execute NppExec Script... (F6)

Script:
```
// Save the current document automatically
npp_save

// Change the directory to the current file's folder
cd $(CURRENT_DIRECTORY)

// Run dotnet build (it automatically looks for a .csproj in this folder)
dotnet build

// Run the single test using .NET
dotnet test
```

### 3. To run all unit tests across different sources,

- Plugins > NppExec > Execute NppExec Script... (F6)

Script:
```
// Save the current document automatically
npp_save

// Change the directory to the current file's folder
cd $(CURRENT_DIRECTORY)

// 1. Create a solution file (if you don't have one),
// I decided to use the --force flag to recreate the file.
dotnet new sln -n CSharp --force

// 2. Add all your test projects to the solution
dotnet sln add ./convert_string_to_camel_case/convert_string_to_camel_case.csproj
dotnet sln add ./find_the_odd_int/find_the_odd_int.csproj
// add more...

// 3. Run all tests across all added projects
dotnet test CSharp.slnx
```