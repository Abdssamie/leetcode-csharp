# Neetcode/LeetCode Practice - C# .NET 10

Test-driven development setup for solving coding problems.

## Quick Start

### Create a new problem:
```bash
./new-problem.sh ProblemName
```

Example:
```bash
./new-problem.sh TwoSum
```

### Run tests:
```bash
dotnet test
```

### Run tests in watch mode:
```bash
dotnet watch test
```

### Run specific test:
```bash
dotnet test --filter "FullyQualifiedName~TwoSum"
```

## Workflow

1. Create problem: `./new-problem.sh ProblemName`
2. Write tests in `tests/ProblemNameTests.cs`
3. Implement solution in `src/ProblemName.cs`
4. Run tests: `dotnet test`
5. Iterate until passing
