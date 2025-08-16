using System.ComponentModel.DataAnnotations;

namespace StaffManagement.Module.Tests.BusinessObjects.DataManagements.Employees.Models;

public class EmployeeGetPayloadTests
{
    [Fact]
    public void EmployeeGetPayload_ShouldInheritFromSXGetPayload()
    {
        // Arrange & Act
        var payload = new EmployeeGetPayload();

        // Assert
        payload.Should().BeAssignableTo<StaffManagement.Domain.ViewModels.SXGetPayload>();
    }

    [Fact]
    public void EmployeeGetPayload_ShouldHaveDefaultPaginationValues()
    {
        // Arrange & Act
        var payload = new EmployeeGetPayload();

        // Assert
        payload.PageIndex.Should().Be(1); // Default from SXPaginationUtil
        payload.PageSize.Should().Be(15); // Default from SXPaginationUtil
    }

    [Fact]
    public void EmployeeGetPayload_ShouldAllowSettingStaffId()
    {
        // Arrange
        var payload = new EmployeeGetPayload();
        var expectedStaffId = "EMP001";

        // Act
        payload.StaffId = expectedStaffId;

        // Assert
        payload.StaffId.Should().Be(expectedStaffId);
    }

    [Fact]
    public void EmployeeGetPayload_ShouldAllowSettingGender()
    {
        // Arrange
        var payload = new EmployeeGetPayload();
        var expectedGender = Gender.Female;

        // Act
        payload.Gender = expectedGender;

        // Assert
        payload.Gender.Should().Be(expectedGender);
    }

    [Fact]
    public void EmployeeGetPayload_ShouldAllowSettingFromDate()
    {
        // Arrange
        var payload = new EmployeeGetPayload();
        var expectedFromDate = new DateTime(2020, 1, 1);

        // Act
        payload.FromDate = expectedFromDate;

        // Assert
        payload.FromDate.Should().Be(expectedFromDate);
    }

    [Fact]
    public void EmployeeGetPayload_ShouldAllowSettingToDate()
    {
        // Arrange
        var payload = new EmployeeGetPayload();
        var expectedToDate = new DateTime(2023, 12, 31);

        // Act
        payload.ToDate = expectedToDate;

        // Assert
        payload.ToDate.Should().Be(expectedToDate);
    }

    [Fact]
    public void EmployeeGetPayload_ShouldAllowNullValues()
    {
        // Arrange & Act
        var payload = new EmployeeGetPayload
        {
            StaffId = null,
            Gender = null,
            FromDate = null,
            ToDate = null
        };

        // Assert
        payload.StaffId.Should().BeNull();
        payload.Gender.Should().BeNull();
        payload.FromDate.Should().BeNull();
        payload.ToDate.Should().BeNull();
    }

    [Theory]
    [InlineData(Gender.Male)]
    [InlineData(Gender.Female)]
    public void EmployeeGetPayload_ShouldAcceptValidGenderValues(Gender gender)
    {
        // Arrange
        var payload = new EmployeeGetPayload();

        // Act
        payload.Gender = gender;

        // Assert
        payload.Gender.Should().Be(gender);
    }

    [Fact]
    public void EmployeeGetPayload_ShouldInheritValidationFromSXGetPayload()
    {
        // Arrange
        var payload = new EmployeeGetPayload
        {
            PageIndex = -1, // Invalid
            PageSize = 999 // Invalid
        };

        var validationContext = new ValidationContext(payload);
        var validationResults = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(payload, validationContext, validationResults, true);

        // Assert
        // The base class should handle validation and reset to defaults
        payload.PageIndex.Should().Be(1);
        payload.PageSize.Should().Be(15);
    }

    [Fact]
    public void EmployeeGetPayload_WithValidPagination_ShouldPassValidation()
    {
        // Arrange
        var payload = new EmployeeGetPayload
        {
            PageIndex = 2,
            PageSize = 25, // Valid page size
            StaffId = "EMP001",
            Gender = Gender.Male,
            FromDate = new DateTime(2020, 1, 1),
            ToDate = new DateTime(2023, 12, 31)
        };

        var validationContext = new ValidationContext(payload);
        var validationResults = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(payload, validationContext, validationResults, true);

        // Assert
        validationResults.Should().BeEmpty();
        payload.PageIndex.Should().Be(2);
        payload.PageSize.Should().Be(25);
    }

    [Fact]
    public void EmployeeGetPayload_ShouldAllowEmptyStringStaffId()
    {
        // Arrange
        var payload = new EmployeeGetPayload();

        // Act
        payload.StaffId = "";

        // Assert
        payload.StaffId.Should().Be("");
    }

    [Fact]
    public void EmployeeGetPayload_ShouldAllowWhitespaceStaffId()
    {
        // Arrange
        var payload = new EmployeeGetPayload();

        // Act
        payload.StaffId = "   ";

        // Assert
        payload.StaffId.Should().Be("   ");
    }

    [Fact]
    public void EmployeeGetPayload_DatePropertiesCanBeIndependentlySet()
    {
        // Arrange
        var payload = new EmployeeGetPayload();
        var fromDate = new DateTime(2020, 1, 1);
        var toDate = new DateTime(2023, 12, 31);

        // Act
        payload.FromDate = fromDate;
        payload.ToDate = null;

        // Assert
        payload.FromDate.Should().Be(fromDate);
        payload.ToDate.Should().BeNull();

        // Act
        payload.ToDate = toDate;
        payload.FromDate = null;

        // Assert
        payload.FromDate.Should().BeNull();
        payload.ToDate.Should().Be(toDate);
    }

    [Fact]
    public void EmployeeGetPayload_ShouldMaintainPropertyIndependence()
    {
        // Arrange
        var payload = new EmployeeGetPayload();

        // Act
        payload.StaffId = "EMP001";
        payload.Gender = Gender.Male;
        payload.FromDate = new DateTime(2020, 1, 1);
        payload.ToDate = new DateTime(2023, 12, 31);
        payload.PageIndex = 3;
        payload.PageSize = 50;

        // Assert
        payload.StaffId.Should().Be("EMP001");
        payload.Gender.Should().Be(Gender.Male);
        payload.FromDate.Should().Be(new DateTime(2020, 1, 1));
        payload.ToDate.Should().Be(new DateTime(2023, 12, 31));
        payload.PageIndex.Should().Be(3);
        payload.PageSize.Should().Be(50);
    }
}