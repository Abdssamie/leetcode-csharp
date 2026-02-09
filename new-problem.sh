#!/bin/bash

# Usage: ./new-problem.sh ProblemName
# Example: ./new-problem.sh TwoSum

if [ $# -ne 1 ]; then
    echo "Usage: ./new-problem.sh ProblemName"
    echo "Example: ./new-problem.sh TwoSum"
    exit 1
fi

PROBLEM_NAME=$1

# Create solution file
cat > "src/${PROBLEM_NAME}.cs" << EOF
namespace Neetcode;

public class ${PROBLEM_NAME}
{
    public void Solution()
    {
        throw new NotImplementedException();
    }
}
EOF

# Create test file
cat > "tests/${PROBLEM_NAME}Tests.cs" << EOF
namespace tests;

using Neetcode;
using Xunit;

public class ${PROBLEM_NAME}Tests
{
    [Fact]
    public void Test1()
    {
        var solution = new ${PROBLEM_NAME}();
        
        Assert.True(false, "Write your test");
    }
}
EOF

echo "✓ Created src/${PROBLEM_NAME}.cs"
echo "✓ Created tests/${PROBLEM_NAME}Tests.cs"
echo ""
echo "Run tests with: dotnet test"
