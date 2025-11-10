# Name Sorter

A .NET Core console application that sorts names by last name, then by given names.

## Overview

This application reads a list of names from a file, sorts them alphabetically (last name first, then given names), and outputs both to the console and to a file named `sorted-names-list.txt`.

## Requirements

- .NET 8.0 SDK or later

## Installation

1. Clone this repository:
```bash
git clone <your-repo-url>
cd NameSorter
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Build the solution:
```bash
dotnet build
```

## Usage

### Running the Application

```bash
dotnet run --project NameSorter/NameSorter.csproj <input-file-path>
```

Example:
```bash
dotnet run --project NameSorter/NameSorter.csproj ./unsorted-names-list.txt
```

Or, after building, run the executable directly:
```bash
cd NameSorter/bin/Debug/net8.0
./NameSorter ./unsorted-names-list.txt
```

### Input File Format

The input file should contain one name per line. Each name must have:
- At least 1 given name
- At most 3 given names
- Exactly 1 last name (the last word)

Example (`unsorted-names-list.txt`):
```
Janet Parsons
Vaughn Lewis
Adonis Julius Archer
Shelby Nathan Yoder
Marin Alvarez
London Lindsey
Beau Tristan Bentley
Leo Gardner
Hunter Uriah Mathew Clarke
Mikayla Lopez
Frankie Conner Ritter
```

### Output

The application will:
1. Print the sorted names to the console
2. Create/overwrite `sorted-names-list.txt` in the current directory

Expected output:
```
Marin Alvarez
Adonis Julius Archer
Beau Tristan Bentley
Hunter Uriah Mathew Clarke
Leo Gardner
Vaughn Lewis
London Lindsey
Mikayla Lopez
Janet Parsons
Frankie Conner Ritter
Shelby Nathan Yoder
```

## Running Tests

Run all tests:
```bash
dotnet test
```

Run tests with detailed output:
```bash
dotnet test --verbosity normal
```

Run tests with coverage (requires additional tools):
```bash
dotnet test /p:CollectCoverage=true
```
