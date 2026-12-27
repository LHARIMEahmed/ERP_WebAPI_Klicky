using ERP_WebAPI.Application.Abstractions;
using ERP_WebAPI.Application.Abstractions.Identity;
using ERP_WebAPI.Application.DTOs.HR;
using ERP_WebAPI.Application.Services.HR;
using ERP_WebAPI.Domain.Abstraction.HR;
using ERP_WebAPI.Domain.Entites.HR;
using Moq;

namespace ERP_WebAPI.Tests;

public class EmployeeServiceTests
{
    [Fact]
    public async Task CreateAsync_WhenDepartmentDoesNotBelongToCompany_ShouldRejectCreation()
    {
        // Arrange
        var entrepriseId = 3;
        var userId = Guid.NewGuid();

        var repository = new Mock<IEmployeeRepository>();
        var currentUser = new Mock<ICurrentUserService>();
        var unitOfWork = new Mock<IUnitOfWork>();

        currentUser.Setup(x => x.EntrepriseId).Returns(entrepriseId);
        currentUser.Setup(x => x.UserId).Returns(userId);

        repository
            .Setup(x => x.ExistsByEmailAsync(
                It.IsAny<string>(), entrepriseId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        repository
            .Setup(x => x.ExistsByEmployeeCINAsync(
                It.IsAny<string>(), entrepriseId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        repository
            .Setup(x => x.DepartmentExistsAsync(
                It.IsAny<Guid>(), entrepriseId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var service = new EmployeeService(
            repository.Object,
            currentUser.Object,
            unitOfWork.Object);

        var request = new CreateEmployeeRequest(
            EmployeeCode: "EMP-TEST-001",
            FirstName: "Test",
            LastName: "Employee",
            Email: "test.employee@example.com",
            PhoneNumber: "0600000000",
            DateOfBirth: new DateTime(1995, 1, 1),
            Address: null,
            RIB: null,
            BankName: null,
            CIN: null,
            Gender: default,
            Nationality: "Moroccan",
            MaritalStatus: default,
            HireDate: new DateTime(2024, 1, 1),
            EmploymentType: default,
            AddressLine: null,
            City: null,
            Country: null,
            Salary: null,
            DepartmentId: Guid.NewGuid(),
            PositionId: Guid.NewGuid()
        );

        // Act
        var exception = await Record.ExceptionAsync(
            () => service.CreateAsync(request));

        // Assert
        Assert.NotNull(exception);
        repository.Verify(
            x => x.AddAsync(
                It.IsAny<Employee>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        unitOfWork.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }
}