# StaffManagement.Module.Tests

This test project contains comprehensive unit tests for the StaffManagement.Module project, specifically focusing on the Employee domain.

## Test Structure

### EmployeeGetAction Tests

#### 1. **EmployeeGetActionTests.cs**
Basic unit tests covering:
- Constructor validation (null repository)
- Payload validation (null payload)
- Repository method calls verification
- Date swapping logic when FromDate > ToDate
- Filter behavior with null/empty values
- Parameter passing with optional args

#### 2. **EmployeeGetActionIntegrationTests.cs**
Integration tests that verify expression building:
- StaffId filtering with Contains logic
- Gender filtering
- Date range filtering (FromDate/ToDate)
- Combined filter scenarios
- Expression compilation and execution
- Boundary condition testing

#### 3. **EmployeeGetActionEdgeCaseTests.cs**
Edge case and error handling tests:
- Repository exception propagation
- Null result handling
- Extremely long StaffId values
- Special characters in StaffId
- Min/Max date values
- Whitespace handling
- Concurrent execution scenarios
- Invalid enum values

#### 4. **EmployeeGetPayloadTests.cs**
Data model tests:
- Property setting and getting
- Inheritance from SXGetPayload
- Default pagination values
- Validation behavior
- Null value handling
- Property independence

## Test Categories

### Unit Tests
- Mock all dependencies
- Test individual methods in isolation
- Verify correct interaction with dependencies
- Fast execution (< 100ms per test)

### Integration Tests  
- Test expression building and compilation
- Verify filter logic with real data structures
- Test cross-component interactions
- Medium execution time (< 500ms per test)

### Edge Case Tests
- Error conditions and exception handling
- Boundary values and extreme inputs
- Concurrent access scenarios
- Resource cleanup verification

## Running Tests

### All Tests
```bash
dotnet test tests/StaffManagement.Module.Tests/
```

### Specific Test Class
```bash
dotnet test tests/StaffManagement.Module.Tests/ --filter "ClassName=EmployeeGetActionTests"
```

### By Category
```bash
dotnet test tests/StaffManagement.Module.Tests/ --filter "Category=Unit"
dotnet test tests/StaffManagement.Module.Tests/ --filter "Category=Integration"
```

### With Coverage
```bash
dotnet test tests/StaffManagement.Module.Tests/ --collect:"XPlat Code Coverage"
```

## Test Patterns Used

### 1. **Arrange-Act-Assert (AAA)**
All tests follow the AAA pattern for clarity and maintainability.

### 2. **Mock Objects with Moq**
- Repository dependencies are mocked
- Callback verification for captured parameters
- Setup/Verify pattern for interaction testing

### 3. **FluentAssertions**
Readable assertion syntax:
```csharp
result.Should().NotBeNull();
exception.ParamName.Should().Be("repository");
```

### 4. **Theory Tests**
Data-driven tests using `[Theory]` and `[InlineData]` for testing multiple scenarios.

### 5. **Expression Testing**
Advanced testing of LINQ expressions:
- Capturing expressions passed to repository
- Compiling and executing expressions with test data
- Verifying filter logic correctness

## Test Data Patterns

### Mock Employee Creation
```csharp
private static Employee CreateMockEmployee(string staffId, Gender gender, DateTime dateOfBirth)
{
    var employee = new Mock<Employee>(Mock.Of<Session>());
    employee.Setup(x => x.StaffId).Returns(staffId);
    employee.Setup(x => x.Gender).Returns(gender);
    employee.Setup(x => x.DateOfBirth).Returns(dateOfBirth);
    return employee.Object;
}
```

### Repository Mock Setup
```csharp
_mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
              .Callback<SXExpressionModel<Employee>>(expr => capturedExpression = expr)
              .Returns(mockResult.Object);
```

## Coverage Goals

- **Line Coverage**: > 95%
- **Branch Coverage**: > 90% 
- **Method Coverage**: 100%

## Testing Best Practices Followed

1. **Single Responsibility**: Each test validates one specific behavior
2. **Independence**: Tests don't depend on each other
3. **Repeatability**: Tests produce same results every time
4. **Self-Validating**: Tests clearly indicate pass/fail
5. **Timely**: Tests written alongside production code

## Future Enhancements

1. Add performance tests for large datasets
2. Add tests for concurrent access scenarios
3. Add integration tests with real database
4. Add property-based testing with FsCheck
5. Add mutation testing to verify test quality
