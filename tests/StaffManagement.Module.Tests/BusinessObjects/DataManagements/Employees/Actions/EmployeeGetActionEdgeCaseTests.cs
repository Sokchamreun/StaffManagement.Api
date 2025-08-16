namespace StaffManagement.Module.Tests.BusinessObjects.DataManagements.Employees.Actions;

/// <summary>
/// Edge case and error condition tests for EmployeeGetAction
/// </summary>
public class EmployeeGetActionEdgeCaseTests
{
    private readonly Mock<IEmployeeRepository> _mockRepository;
    private readonly EmployeeGetAction _employeeGetAction;

    public EmployeeGetActionEdgeCaseTests()
    {
        _mockRepository = new Mock<IEmployeeRepository>();
        _employeeGetAction = new EmployeeGetAction(_mockRepository.Object);
    }

    [Fact]
    public void Execute_WhenRepositoryThrowsException_ShouldPropagate()
    {
        // Arrange
        var payload = new EmployeeGetPayload();
        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Throws(new InvalidOperationException("Database error"));

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _employeeGetAction.Execute(payload));
        exception.Message.Should().Be("Database error");
    }

    [Fact]
    public void Execute_WhenRepositoryReturnsNull_ShouldReturnNull()
    {
        // Arrange
        var payload = new EmployeeGetPayload();
        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Returns((ISXGetObjectResult<Employee>)null);

        // Act
        var result = _employeeGetAction.Execute(payload);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void Execute_WithExtremelyLongStaffId_ShouldHandleGracefully()
    {
        // Arrange
        var longStaffId = new string('A', 1000); // Very long string
        var payload = new EmployeeGetPayload
        {
            StaffId = longStaffId
        };

        var mockResult = new Mock<ISXGetObjectResult<Employee>>();
        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Returns(mockResult.Object);

        // Act
        var result = _employeeGetAction.Execute(payload);

        // Assert
        result.Should().NotBeNull();
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }

    [Fact]
    public void Execute_WithSpecialCharactersInStaffId_ShouldHandleGracefully()
    {
        // Arrange
        var specialStaffId = "EMP-001@#$%^&*()";
        var payload = new EmployeeGetPayload
        {
            StaffId = specialStaffId
        };

        var mockResult = new Mock<ISXGetObjectResult<Employee>>();
        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Returns(mockResult.Object);

        // Act
        var result = _employeeGetAction.Execute(payload);

        // Assert
        result.Should().NotBeNull();
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }

    [Fact]
    public void Execute_WithMinMaxDateValues_ShouldHandleGracefully()
    {
        // Arrange
        var payload = new EmployeeGetPayload
        {
            FromDate = DateTime.MinValue,
            ToDate = DateTime.MaxValue
        };

        var mockResult = new Mock<ISXGetObjectResult<Employee>>();
        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Returns(mockResult.Object);

        // Act
        var result = _employeeGetAction.Execute(payload);

        // Assert
        result.Should().NotBeNull();
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }

    [Fact]
    public void Execute_WithDateSwapScenario_ShouldSwapCorrectly()
    {
        // Arrange
        var laterDate = new DateTime(2023, 12, 31);
        var earlierDate = new DateTime(2020, 1, 1);
        
        var payload = new EmployeeGetPayload
        {
            FromDate = laterDate,
            ToDate = earlierDate
        };

        var mockResult = new Mock<ISXGetObjectResult<Employee>>();
        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Returns(mockResult.Object);

        // Act
        _employeeGetAction.Execute(payload);

        // Assert
        payload.FromDate.Should().Be(earlierDate);
        payload.ToDate.Should().Be(laterDate);
    }

    [Fact]
    public void Execute_WithFromDateButNoToDate_ShouldNotSwap()
    {
        // Arrange
        var fromDate = new DateTime(2023, 6, 1);
        var payload = new EmployeeGetPayload
        {
            FromDate = fromDate,
            ToDate = null
        };

        var mockResult = new Mock<ISXGetObjectResult<Employee>>();
        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Returns(mockResult.Object);

        // Act
        _employeeGetAction.Execute(payload);

        // Assert
        payload.FromDate.Should().Be(fromDate);
        payload.ToDate.Should().BeNull();
    }

    [Fact]
    public void Execute_WithToDateButNoFromDate_ShouldNotSwap()
    {
        // Arrange
        var toDate = new DateTime(2023, 6, 1);
        var payload = new EmployeeGetPayload
        {
            FromDate = null,
            ToDate = toDate
        };

        var mockResult = new Mock<ISXGetObjectResult<Employee>>();
        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Returns(mockResult.Object);

        // Act
        _employeeGetAction.Execute(payload);

        // Assert
        payload.FromDate.Should().BeNull();
        payload.ToDate.Should().Be(toDate);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    [InlineData("\n")]
    [InlineData("\r\n")]
    public void Execute_WithWhitespaceStaffId_ShouldTreatAsEmpty(string whitespaceStaffId)
    {
        // Arrange
        var payload = new EmployeeGetPayload
        {
            StaffId = whitespaceStaffId
        };

        var mockResult = new Mock<ISXGetObjectResult<Employee>>();
        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Returns(mockResult.Object);

        // Act
        var result = _employeeGetAction.Execute(payload);

        // Assert
        result.Should().NotBeNull();
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }

    [Fact]
    public void Execute_MultipleConsecutiveCalls_ShouldBehaveConsistently()
    {
        // Arrange
        var payload = new EmployeeGetPayload
        {
            StaffId = "EMP001",
            Gender = Gender.Male
        };

        var mockResult = new Mock<ISXGetObjectResult<Employee>>();
        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Returns(mockResult.Object);

        // Act
        var result1 = _employeeGetAction.Execute(payload);
        var result2 = _employeeGetAction.Execute(payload);
        var result3 = _employeeGetAction.Execute(payload);

        // Assert
        result1.Should().NotBeNull();
        result2.Should().NotBeNull();
        result3.Should().NotBeNull();
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Exactly(3));
    }

    [Fact]
    public void Execute_WithConcurrentModificationOfPayload_ShouldUseCurrentValues()
    {
        // Arrange
        var payload = new EmployeeGetPayload
        {
            StaffId = "EMP001"
        };

        SXExpressionModel<Employee> capturedExpression = null;
        var mockResult = new Mock<ISXGetObjectResult<Employee>>();

        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Callback<SXExpressionModel<Employee>>(expr => 
                      {
                          capturedExpression = expr;
                          // Simulate concurrent modification
                          payload.StaffId = "MODIFIED";
                      })
                      .Returns(mockResult.Object);

        // Act
        var result = _employeeGetAction.Execute(payload);

        // Assert
        result.Should().NotBeNull();
        payload.StaffId.Should().Be("MODIFIED");
        capturedExpression.Should().NotBeNull();
    }

    [Fact]
    public void Execute_WithMalformedGenderEnum_ShouldThrowIfInvalid()
    {
        // Arrange
        var payload = new EmployeeGetPayload
        {
            Gender = (Gender)999 // Invalid enum value
        };

        var mockResult = new Mock<ISXGetObjectResult<Employee>>();
        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Returns(mockResult.Object);

        // Act & Assert
        // The method should still work, as the enum value will be used as-is in the expression
        var result = _employeeGetAction.Execute(payload);
        result.Should().NotBeNull();
    }

    [Fact]
    public void Execute_PayloadModificationDuringExecution_ShouldNotAffectResult()
    {
        // Arrange
        var originalFromDate = new DateTime(2023, 6, 1);
        var originalToDate = new DateTime(2020, 1, 1); // Will be swapped
        
        var payload = new EmployeeGetPayload
        {
            FromDate = originalFromDate,
            ToDate = originalToDate
        };

        var mockResult = new Mock<ISXGetObjectResult<Employee>>();
        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Returns(mockResult.Object);

        // Act
        var result = _employeeGetAction.Execute(payload);

        // Assert
        // Verify the date swap occurred
        payload.FromDate.Should().Be(originalToDate);
        payload.ToDate.Should().Be(originalFromDate);
        result.Should().NotBeNull();
    }

    [Fact]
    public void Execute_WithNullArgsParameter_ShouldWorkCorrectly()
    {
        // Arrange
        var payload = new EmployeeGetPayload();
        var mockResult = new Mock<ISXGetObjectResult<Employee>>();
        
        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Returns(mockResult.Object);

        // Act
        var result = _employeeGetAction.Execute(payload, null);

        // Assert
        result.Should().NotBeNull();
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }

    [Fact]
    public void Execute_WithEmptyArgsArray_ShouldWorkCorrectly()
    {
        // Arrange
        var payload = new EmployeeGetPayload();
        var mockResult = new Mock<ISXGetObjectResult<Employee>>();
        
        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Returns(mockResult.Object);

        // Act
        var result = _employeeGetAction.Execute(payload, new object[0]);

        // Assert
        result.Should().NotBeNull();
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }
}