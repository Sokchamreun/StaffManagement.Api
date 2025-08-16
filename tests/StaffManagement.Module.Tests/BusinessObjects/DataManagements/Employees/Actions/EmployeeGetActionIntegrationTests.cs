namespace StaffManagement.Module.Tests.BusinessObjects.DataManagements.Employees.Actions;

/// <summary>
/// Integration tests for EmployeeGetAction that verify the expression building behavior
/// Note: These tests focus on verifying expression structure rather than execution since XPO entities cannot be mocked
/// </summary>
public class EmployeeGetActionIntegrationTests
{
    private readonly Mock<IEmployeeRepository> _mockRepository;
    private readonly EmployeeGetAction _employeeGetAction;

    public EmployeeGetActionIntegrationTests()
    {
        _mockRepository = new Mock<IEmployeeRepository>();
        _employeeGetAction = new EmployeeGetAction(_mockRepository.Object);
    }

    [Fact]
    public void Execute_ExpressionBuilder_ShouldCreateExpressionWithStaffIdFilter()
    {
        // Arrange
        var payload = new EmployeeGetPayload
        {
            StaffId = "EMP001"
        };

        Expression<Func<Employee, bool>> capturedExpression = null;
        var mockResult = new Mock<ISXGetObjectResult<Employee>>();

        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Callback<SXExpressionModel<Employee>>(model => capturedExpression = model.Expression)
                      .Returns(mockResult.Object);

        // Act
        _employeeGetAction.Execute(payload);

        // Assert
        capturedExpression.Should().NotBeNull();
        capturedExpression.ToString().Should().Contain("StaffId");
        capturedExpression.ToString().Should().Contain("Contains");
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }

    [Fact]
    public void Execute_ExpressionBuilder_ShouldCreateExpressionWithGenderFilter()
    {
        // Arrange
        var payload = new EmployeeGetPayload
        {
            Gender = Gender.Female
        };

        Expression<Func<Employee, bool>> capturedExpression = null;
        var mockResult = new Mock<ISXGetObjectResult<Employee>>();

        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Callback<SXExpressionModel<Employee>>(model => capturedExpression = model.Expression)
                      .Returns(mockResult.Object);

        // Act
        _employeeGetAction.Execute(payload);

        // Assert
        capturedExpression.Should().NotBeNull();
        capturedExpression.ToString().Should().Contain("Gender");
        // Gender enum is converted to integer in the expression
        capturedExpression.ToString().Should().Contain("Convert");
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }

    [Fact]
    public void Execute_ExpressionBuilder_ShouldCreateExpressionWithDateRangeFilter()
    {
        // Arrange
        var fromDate = new DateTime(1985, 1, 1);
        var toDate = new DateTime(1995, 12, 31);
        
        var payload = new EmployeeGetPayload
        {
            FromDate = fromDate,
            ToDate = toDate
        };

        Expression<Func<Employee, bool>> capturedExpression = null;
        var mockResult = new Mock<ISXGetObjectResult<Employee>>();

        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Callback<SXExpressionModel<Employee>>(model => capturedExpression = model.Expression)
                      .Returns(mockResult.Object);

        // Act
        _employeeGetAction.Execute(payload);

        // Assert
        capturedExpression.Should().NotBeNull();
        capturedExpression.ToString().Should().Contain("DateOfBirth");
        capturedExpression.ToString().Should().Contain("Date");
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }

    [Fact]
    public void Execute_ExpressionBuilder_ShouldCreateCombinedFiltersExpression()
    {
        // Arrange
        var payload = new EmployeeGetPayload
        {
            StaffId = "EMP",
            Gender = Gender.Male,
            FromDate = new DateTime(1985, 1, 1),
            ToDate = new DateTime(1995, 12, 31)
        };

        Expression<Func<Employee, bool>> capturedExpression = null;
        var mockResult = new Mock<ISXGetObjectResult<Employee>>();

        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Callback<SXExpressionModel<Employee>>(model => capturedExpression = model.Expression)
                      .Returns(mockResult.Object);

        // Act
        _employeeGetAction.Execute(payload);

        // Assert
        capturedExpression.Should().NotBeNull();
        
        var expressionString = capturedExpression.ToString();
        expressionString.Should().Contain("StaffId");
        expressionString.Should().Contain("Gender");
        expressionString.Should().Contain("DateOfBirth");
        // Note: Gender enum values are converted to integers in the expression
        expressionString.Should().Contain("Convert");
        
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }

    [Theory]
    [InlineData("", "IsNullOrEmpty")]
    [InlineData(null, "IsNullOrEmpty")]
    [InlineData("EMP", "Contains")]
    public void Execute_ExpressionBuilder_StaffIdFilterBehavior(string filterStaffId, string expectedOperation)
    {
        // Arrange
        var payload = new EmployeeGetPayload
        {
            StaffId = filterStaffId
        };

        Expression<Func<Employee, bool>> capturedExpression = null;
        var mockResult = new Mock<ISXGetObjectResult<Employee>>();

        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Callback<SXExpressionModel<Employee>>(model => capturedExpression = model.Expression)
                      .Returns(mockResult.Object);

        // Act
        _employeeGetAction.Execute(payload);

        // Assert
        capturedExpression.Should().NotBeNull();
        
        var expressionString = capturedExpression.ToString();
        expressionString.Should().Contain(expectedOperation);
        
        // Verify the expression contains StaffId reference
        if (!string.IsNullOrEmpty(filterStaffId))
        {
            expressionString.Should().Contain("StaffId");
        }
        
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }

    [Fact]
    public void Execute_ExpressionBuilder_ShouldHandleNullFiltersCorrectly()
    {
        // Arrange
        var payload = new EmployeeGetPayload
        {
            StaffId = null,
            Gender = null,
            FromDate = null,
            ToDate = null
        };

        Expression<Func<Employee, bool>> capturedExpression = null;
        var mockResult = new Mock<ISXGetObjectResult<Employee>>();

        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Callback<SXExpressionModel<Employee>>(model => capturedExpression = model.Expression)
                      .Returns(mockResult.Object);

        // Act
        _employeeGetAction.Execute(payload);

        // Assert
        capturedExpression.Should().NotBeNull();
        
        // When all filters are null, the expression should handle null checks appropriately
        var expressionString = capturedExpression.ToString();
        expressionString.Should().Contain("IsNullOrEmpty");
        
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }

    [Fact]
    public void Execute_ExpressionBuilder_ShouldVerifyExpressionStructure()
    {
        // Arrange
        var payload = new EmployeeGetPayload
        {
            StaffId = "TEST",
            Gender = Gender.Female,
            FromDate = new DateTime(2020, 1, 1),
            ToDate = new DateTime(2020, 12, 31)
        };

        SXExpressionModel<Employee> capturedModel = null;
        var mockResult = new Mock<ISXGetObjectResult<Employee>>();

        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Callback<SXExpressionModel<Employee>>(model => capturedModel = model)
                      .Returns(mockResult.Object);

        // Act
        _employeeGetAction.Execute(payload);

        // Assert
        capturedModel.Should().NotBeNull();
        capturedModel.Expression.Should().NotBeNull();
        
        // Verify expression type
        capturedModel.Expression.Should().BeAssignableTo<Expression<Func<Employee, bool>>>();
        
        // Verify the expression can be compiled (basic syntax check)
        var compiledExpression = capturedModel.Expression.Compile();
        compiledExpression.Should().NotBeNull();
        
        _mockRepository.Verify(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()), Times.Once);
    }

    [Fact]
    public void Execute_ExpressionBuilder_ShouldVerifyParameterTypes()
    {
        // Arrange
        var payload = new EmployeeGetPayload
        {
            StaffId = "TEST123"
        };

        Expression<Func<Employee, bool>> capturedExpression = null;
        var mockResult = new Mock<ISXGetObjectResult<Employee>>();

        _mockRepository.Setup(x => x.GetObjects(It.IsAny<SXExpressionModel<Employee>>()))
                      .Callback<SXExpressionModel<Employee>>(model => capturedExpression = model.Expression)
                      .Returns(mockResult.Object);

        // Act
        _employeeGetAction.Execute(payload);

        // Assert
        capturedExpression.Should().NotBeNull();
        capturedExpression.Parameters.Should().HaveCount(1);
        capturedExpression.Parameters[0].Type.Should().Be(typeof(Employee));
        capturedExpression.ReturnType.Should().Be(typeof(bool));
    }
}