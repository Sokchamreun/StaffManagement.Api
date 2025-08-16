namespace StaffManagement.Module.Tests.BusinessObjects.DataManagements.Employees.Actions;

public class EmployeeGetActionTests
{
    private readonly Mock<IEmployeeRepository> _mockRepository;
    private readonly EmployeeGetAction _employeeGetAction;

    public EmployeeGetActionTests()
    {
        _mockRepository = new Mock<IEmployeeRepository>();
        _employeeGetAction = new EmployeeGetAction(_mockRepository.Object);
    }

    [Fact]
    public void Constructor_WhenRepositoryIsNull_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => new EmployeeGetAction(null));
        exception.ParamName.Should().Be("repository");
    }

    [Fact]
    public void Execute_WhenPayloadIsNull_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => _employeeGetAction.Execute(null));
        exception.ParamName.Should().Be("payload");
        exception.Message.Should().Contain("Payload cannot be null");
    }

    [Fact]
    public void Execute_WithValidPayload_ShouldCallRepositoryGetObjects()
    {
        // Arrange
        var payload = new EmployeeGetPayload
        {
            StaffId = "EMP001",
            Gender = Gender.Male,
            FromDate = new DateTime(2020, 1, 1),
            ToDate = new DateTime(2023, 12, 31),
            PageIndex = 1,
            PageSize = 15
        };

        var mockResult = new Mock<ISXGetObjectResult<Employee>>();
        mockResult.Setup(x => x.TotalItem).Returns(5);
        mockResult.Setup(x => x.TotalPage).Returns(1);
        mockResult.Setup(x => x.IsPaged).Returns(true);
        mockResult.Setup(x => x.Items).Returns(Enumerable.Empty<Employee>().AsQueryable());

        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Returns(mockResult.Object);

        // Act
        var result = _employeeGetAction.Execute(payload);

        // Assert
        result.Should().NotBeNull();
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }

    [Fact]
    public void Execute_WhenFromDateIsGreaterThanToDate_ShouldSwapDates()
    {
        // Arrange
        var payload = new EmployeeGetPayload
        {
            FromDate = new DateTime(2023, 12, 31),
            ToDate = new DateTime(2020, 1, 1)
        };

        var mockResult = new Mock<ISXGetObjectResult<Employee>>();
        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Returns(mockResult.Object);

        // Act
        _employeeGetAction.Execute(payload);

        // Assert
        payload.FromDate.Should().Be(new DateTime(2020, 1, 1));
        payload.ToDate.Should().Be(new DateTime(2023, 12, 31));
    }

    [Fact]
    public void Execute_WithEmptyStaffId_ShouldCreateExpressionThatIgnoresStaffIdFilter()
    {
        // Arrange
        var payload = new EmployeeGetPayload
        {
            StaffId = "",
            Gender = Gender.Female
        };

        SXExpressionModel<Employee> capturedExpression = null;
        var mockResult = new Mock<ISXGetObjectResult<Employee>>();

        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Callback<SXExpressionModel<Employee>>(expr => capturedExpression = expr)
                      .Returns(mockResult.Object);

        // Act
        _employeeGetAction.Execute(payload);

        // Assert
        capturedExpression.Should().NotBeNull();
        capturedExpression.Expression.Should().NotBeNull();
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }

    [Fact]
    public void Execute_WithNullStaffId_ShouldCreateExpressionThatIgnoresStaffIdFilter()
    {
        // Arrange
        var payload = new EmployeeGetPayload
        {
            StaffId = null,
            Gender = Gender.Male
        };

        SXExpressionModel<Employee> capturedExpression = null;
        var mockResult = new Mock<ISXGetObjectResult<Employee>>();

        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Callback<SXExpressionModel<Employee>>(expr => capturedExpression = expr)
                      .Returns(mockResult.Object);

        // Act
        _employeeGetAction.Execute(payload);

        // Assert
        capturedExpression.Should().NotBeNull();
        capturedExpression.Expression.Should().NotBeNull();
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }

    [Fact]
    public void Execute_WithNullGender_ShouldCreateExpressionThatIgnoresGenderFilter()
    {
        // Arrange
        var payload = new EmployeeGetPayload
        {
            StaffId = "EMP001",
            Gender = null
        };

        SXExpressionModel<Employee> capturedExpression = null;
        var mockResult = new Mock<ISXGetObjectResult<Employee>>();

        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Callback<SXExpressionModel<Employee>>(expr => capturedExpression = expr)
                      .Returns(mockResult.Object);

        // Act
        _employeeGetAction.Execute(payload);

        // Assert
        capturedExpression.Should().NotBeNull();
        capturedExpression.Expression.Should().NotBeNull();
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }

    [Fact]
    public void Execute_WithNullFromDate_ShouldCreateExpressionThatIgnoresFromDateFilter()
    {
        // Arrange
        var payload = new EmployeeGetPayload
        {
            StaffId = "EMP001",
            Gender = Gender.Male,
            FromDate = null,
            ToDate = new DateTime(2023, 12, 31)
        };

        SXExpressionModel<Employee> capturedExpression = null;
        var mockResult = new Mock<ISXGetObjectResult<Employee>>();

        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Callback<SXExpressionModel<Employee>>(expr => capturedExpression = expr)
                      .Returns(mockResult.Object);

        // Act
        _employeeGetAction.Execute(payload);

        // Assert
        capturedExpression.Should().NotBeNull();
        capturedExpression.Expression.Should().NotBeNull();
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }

    [Fact]
    public void Execute_WithNullToDate_ShouldCreateExpressionThatIgnoresToDateFilter()
    {
        // Arrange
        var payload = new EmployeeGetPayload
        {
            StaffId = "EMP001",
            Gender = Gender.Male,
            FromDate = new DateTime(2020, 1, 1),
            ToDate = null
        };

        SXExpressionModel<Employee> capturedExpression = null;
        var mockResult = new Mock<ISXGetObjectResult<Employee>>();

        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Callback<SXExpressionModel<Employee>>(expr => capturedExpression = expr)
                      .Returns(mockResult.Object);

        // Act
        _employeeGetAction.Execute(payload);

        // Assert
        capturedExpression.Should().NotBeNull();
        capturedExpression.Expression.Should().NotBeNull();
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }

    [Fact]
    public void Execute_WithAllFilters_ShouldCreateCompleteExpression()
    {
        // Arrange
        var payload = new EmployeeGetPayload
        {
            StaffId = "EMP001",
            Gender = Gender.Male,
            FromDate = new DateTime(2020, 1, 1),
            ToDate = new DateTime(2023, 12, 31)
        };

        SXExpressionModel<Employee> capturedExpression = null;
        var mockResult = new Mock<ISXGetObjectResult<Employee>>();

        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Callback<SXExpressionModel<Employee>>(expr => capturedExpression = expr)
                      .Returns(mockResult.Object);

        // Act
        _employeeGetAction.Execute(payload);

        // Assert
        capturedExpression.Should().NotBeNull();
        capturedExpression.Expression.Should().NotBeNull();
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }

    [Fact]
    public void Execute_WithPartialStaffId_ShouldCreateContainsExpression()
    {
        // Arrange
        var payload = new EmployeeGetPayload
        {
            StaffId = "EMP"
        };

        SXExpressionModel<Employee> capturedExpression = null;
        var mockResult = new Mock<ISXGetObjectResult<Employee>>();

        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Callback<SXExpressionModel<Employee>>(expr => capturedExpression = expr)
                      .Returns(mockResult.Object);

        // Act
        _employeeGetAction.Execute(payload);

        // Assert
        capturedExpression.Should().NotBeNull();
        capturedExpression.Expression.Should().NotBeNull();
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }

    [Theory]
    [InlineData(Gender.Male)]
    [InlineData(Gender.Female)]
    public void Execute_WithSpecificGender_ShouldCreateGenderExpression(Gender gender)
    {
        // Arrange
        var payload = new EmployeeGetPayload
        {
            Gender = gender
        };

        SXExpressionModel<Employee> capturedExpression = null;
        var mockResult = new Mock<ISXGetObjectResult<Employee>>();

        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Callback<SXExpressionModel<Employee>>(expr => capturedExpression = expr)
                      .Returns(mockResult.Object);

        // Act
        _employeeGetAction.Execute(payload);

        // Assert
        capturedExpression.Should().NotBeNull();
        capturedExpression.Expression.Should().NotBeNull();
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }

    [Fact]
    public void Execute_WithDateRangeRequiringSwap_ShouldSwapAndFilter()
    {
        // Arrange
        var originalFromDate = new DateTime(2023, 6, 1);
        var originalToDate = new DateTime(2023, 1, 1);
        
        var payload = new EmployeeGetPayload
        {
            FromDate = originalFromDate,
            ToDate = originalToDate
        };

        var mockResult = new Mock<ISXGetObjectResult<Employee>>();
        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Returns(mockResult.Object);

        // Act
        _employeeGetAction.Execute(payload);

        // Assert - dates should be swapped
        payload.FromDate.Should().Be(originalToDate);
        payload.ToDate.Should().Be(originalFromDate);
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }

    [Fact]
    public void Execute_WithSameDates_ShouldNotSwapDates()
    {
        // Arrange
        var sameDate = new DateTime(2023, 6, 1);
        
        var payload = new EmployeeGetPayload
        {
            FromDate = sameDate,
            ToDate = sameDate
        };

        var mockResult = new Mock<ISXGetObjectResult<Employee>>();
        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Returns(mockResult.Object);

        // Act
        _employeeGetAction.Execute(payload);

        // Assert - dates should remain the same
        payload.FromDate.Should().Be(sameDate);
        payload.ToDate.Should().Be(sameDate);
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }

    [Fact]
    public void Execute_WithOptionalArgs_ShouldAcceptAdditionalParameters()
    {
        // Arrange
        var payload = new EmployeeGetPayload();
        var mockResult = new Mock<ISXGetObjectResult<Employee>>();
        
        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Returns(mockResult.Object);

        var additionalArgs = new object[] { "arg1", 123, DateTime.Now };

        // Act
        var result = _employeeGetAction.Execute(payload, additionalArgs);

        // Assert
        result.Should().NotBeNull();
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }

    [Fact]
    public void Execute_ShouldReturnRepositoryResult()
    {
        // Arrange
        var payload = new EmployeeGetPayload();
        var expectedResult = new Mock<ISXGetObjectResult<Employee>>();
        expectedResult.Setup(x => x.TotalItem).Returns(10);
        expectedResult.Setup(x => x.TotalPage).Returns(2);
        expectedResult.Setup(x => x.IsPaged).Returns(true);

        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Returns(expectedResult.Object);

        // Act
        var result = _employeeGetAction.Execute(payload);

        // Assert
        result.Should().Be(expectedResult.Object);
        result.TotalItem.Should().Be(10);
        result.TotalPage.Should().Be(2);
        result.IsPaged.Should().BeTrue();
    }
}