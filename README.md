# C# .NET 10 – My C# Programming Playground

A programming project with NUnit unit testing designed to master core programming concepts in C# and .NET 10.

## Overview

- Developed using Notepad++ and the NppExec (ver. 0.8.10) plugin to run .NET.
This drastically reduces memory usage on Windows 11 systems with limited available RAM.

> **Important note:** Always open the project (i.e., `csharp`) via File > Open Folder as Workspace to seamlessly use the following NppExec script in Notepad++.

### 1. To run a debug file,

- (Keep Folder as Workspace open) Plugins > NppExec > Execute NppExec Script... (F6)

Script:
```
// Save the current document automatically
npp_save

// Change the directory to the workspace item directory
cd $(WORKSPACE_ITEM_PATH)

// Run the single C# file directly using .NET
dotnet run --file debug.cs
```

### 2. To perform unit testing,

- Keep Folder as Workspace open > Click/Select a specific subfolder (`find_the_odd_int`) > Plugins > NppExec > Execute NppExec Script... (F6)

Script:

**Note:** No need to add the `--filter` option when the unit test is an actual test (i.e., found in `program.cs` and `test.cs`), because either there is no test category or it is already defined in the `.csproj` file (see the `roman_numerals_decoder` exercise for reference).

```
// Save the current document automatically
npp_save

// Change the directory to the workspace item directory
cd $(WORKSPACE_ITEM_PATH)

// Run dotnet build (it automatically looks for a .csproj in this folder)
dotnet build

// Run the single test using .NET
dotnet test
```

**Note:** To properly use the script below, add `[Category("{name}")]` under the `[TestFixture]` attribute of each class so that each test class is treated as a unique test set. The `VSTestTestCaseFilter` configuration in the `.csproj` file is defined to target a specific test set when running unit tests for the entire project or without the `--filter` option (see the `roman_numerals_decoder` exercise for reference).

```
// Save the current document automatically
npp_save

// Change the directory to the workspace item directory
cd $(WORKSPACE_ITEM_PATH)

// Run dotnet build (it automatically looks for a .csproj in this folder)
dotnet build

// Run the single test using .NET
dotnet test --filter "TestCategory=DebugTest"
```

### 3. To run all unit tests across different sources,

- Keep Folder as Workspace open (No need to click/select a specific subfolder) > Plugins > NppExec > Execute NppExec Script... (F6)

Script:

**Recommended:** If a solution file already exists, see scripts 1 and 2, but skip script 3

**1.** Check all existing exercises and test the entire project

```
// Save the current document automatically
npp_save

// Change the directory to the workspace root directory
cd $(WORKSPACE_ITEM_ROOT)

// Inspect what's already registered
dotnet sln CSharp.slnx list

// Run all tests across all added projects
dotnet test CSharp.slnx
```

**2.** Check all existing exercises, add a single new exercise, check them all again to verify the new addition, and then test the entire project

```
// Save the current document automatically
npp_save

// Change the directory to the workspace root directory
cd $(WORKSPACE_ITEM_ROOT)

// Inspect what's already registered
dotnet sln CSharp.slnx list

// Add your test exercise to the solution
dotnet sln CSharp.slnx add ./roman_numerals_helper/rnh.csproj

// Reinspect what's already registered
dotnet sln CSharp.slnx list

// Run all tests across all added projects
dotnet test CSharp.slnx
```

**3.** Force the file to be created (overwriting it if it already exists), add multiple exercises, review them to verify that they were added, and then test the entire project

```
// Save the current document automatically
npp_save

// Change the directory to the workspace root directory
cd $(WORKSPACE_ITEM_ROOT)

// Create a solution file (if you don't have one),
// I decided to use the --force flag to force the file to be recreated.
dotnet new sln -n CSharp --force

// Add all your test projects to the solution
dotnet sln add ./convert_string_to_camel_case/cstcc.csproj
dotnet sln add ./find_the_odd_int/ftoi.csproj
dotnet sln add ./unique_in_order/uio.csproj
dotnet sln add ./count_characters_in_your_string/cciys.csproj
dotnet sln add ./create_phone_number/cpn.csproj
// add more...

// Inspect what's already registered
dotnet sln CSharp.slnx list

// Run all tests across all added projects
dotnet test CSharp.slnx
```

> **Note:** Open the NppExec Console, then run the `help` command for more info.
> Visit [Codewars: Completed Kata](https://www.codewars.com/users/DevQt/completed) to see the description of each exercise.