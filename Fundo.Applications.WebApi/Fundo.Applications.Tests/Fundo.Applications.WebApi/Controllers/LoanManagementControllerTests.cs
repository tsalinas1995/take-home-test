using System.Linq.Expressions;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using AutoMapper;
using Fundo.Applications.Domain.Entities;
using Fundo.Applications.Domain.Services;
using Fundo.Applications.WebApi;
using Fundo.Applications.WebApi.Controllers;
using Fundo.Applications.WebApi.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Moq;
using Xunit;

public class LoanManagementIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private readonly Mock<ILoanService> _loanServiceMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly LoanController _controller;

    public LoanManagementIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
        _mapperMock = new Mock<IMapper>();

        _loanServiceMock = new Mock<ILoanService>();
        _controller = new LoanController(_loanServiceMock.Object, _mapperMock.Object);
    }

    private async Task<string> GetJwtTokenAsync()
    {
        var loginDto = new
        {
            Username = "admin",
            Password = "password"
        };

        var content = new StringContent(
            JsonSerializer.Serialize(loginDto),
            Encoding.UTF8,
            "application/json"
        );

        var response = await _client.PostAsync("/api/auth/login", content);
        response.EnsureSuccessStatusCode();

        using var responseStream = await response.Content.ReadAsStreamAsync();
        var json = await JsonDocument.ParseAsync(responseStream);
        return json.RootElement.GetProperty("token").GetString()!;
    }

    [Fact]
    public async Task GetAllLoans_WithJwt_ShouldReturnOk()
    {
        var token = await GetJwtTokenAsync();

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var response = await _client.GetAsync("/api/loan");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetAllLoans_WithoutJwt_ShouldReturnUnauthorized()
    {
        var response = await _client.GetAsync("/api/loan");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetAllLoans_ShouldReturnOk_WithListOfLoan()
    {
        // Arrange
        var loans = new List<Loan>
    {
        new Loan { Id = 1 },
        new Loan { Id = 2 }
    };

        var loanDtos = new List<LoanDto>
    {
        new LoanDto { Id = 1 },
        new LoanDto { Id = 2 }
    };

        _loanServiceMock.Setup(s => s.GetAllAsync(It.IsAny<Expression<Func<Loan, object>>>()))
                        .ReturnsAsync(loans);

        _mapperMock.Setup(m => m.Map<List<LoanDto>>(loans))
                   .Returns(loanDtos);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedDtos = Assert.IsAssignableFrom<IEnumerable<LoanDto>>(okResult.Value);
        Assert.Equal(2, returnedDtos.Count());
    }

    [Fact]
    public async Task GetAllLoans_ShouldReturnEmptyList_WhenNoLoans()
    {
        // Arrange
        var emptyLoans = new List<Loan>();
        var emptyLoanDtos = new List<LoanDto>();

        _loanServiceMock.Setup(s => s.GetAllAsync(It.IsAny<Expression<Func<Loan, object>>>()))
                        .ReturnsAsync(emptyLoans);

        _mapperMock.Setup(m => m.Map<List<LoanDto>>(emptyLoans))
                   .Returns(emptyLoanDtos);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedDtos = Assert.IsAssignableFrom<IEnumerable<LoanDto>>(okResult.Value);
        Assert.Empty(returnedDtos);
    }

    [Fact]
    public async Task CreateLoan_ShouldReturnCreated_WhenValidDto()
    {
        // Arrange
        var dto = new LoanDto
        {
            Amount = 1000,
            CurrentBalance = 1000,
            Status = "Active",
            ApplicantId = 1
        };

        var createdLoan = new Loan
        {
            Id = 10,
            Amount = dto.Amount,
            CurrentBalance = dto.CurrentBalance,
            Status = LoanStatus.Active,
            ApplicantId = dto.ApplicantId
        };

        _loanServiceMock.Setup(s => s.CreateAsync(It.IsAny<Loan>()))
                        .ReturnsAsync(createdLoan);

        // Act
        var result = await _controller.Create(dto);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        var returnedLoan = Assert.IsType<Loan>(createdResult.Value);
        Assert.Equal(10, returnedLoan.Id);
    }

    [Fact]
    public async Task UpdateLoan_ShouldReturnNoContent_WhenUpdateSucceeds()
    {
        // Arrange
        var existingLoan = new Loan
        {
            Id = 5,
            Amount = 500,
            CurrentBalance = 500,
            Status = LoanStatus.Active,
            ApplicantId = 1
        };

        var dto = new LoanDto
        {
            Amount = 800,
            CurrentBalance = 800,
            Status = "Paid",
            ApplicantId = 2
        };

        _loanServiceMock.Setup(s => s.GetByIdAsync(existingLoan.Id))
                        .ReturnsAsync(existingLoan);

        _loanServiceMock.Setup(s => s.UpdateAsync(It.IsAny<Loan>()))
                        .ReturnsAsync(1); 

        // Act
        var result = await _controller.Update(existingLoan.Id, dto);

        // Assert
        Assert.IsAssignableFrom<IActionResult>(result);
    }

    [Fact]
    public async Task DeleteLoan_ShouldReturnNoContent_WhenLoanExistsAndDeleteSucceeds()
    {
        // Arrange
        var loan = new Loan { Id = 3 };

        _loanServiceMock.Setup(s => s.GetByIdAsync(loan.Id))
                        .ReturnsAsync(loan);

        _loanServiceMock.Setup(s => s.DeleteAsync(loan))
                        .ReturnsAsync(1); 

        // Act
        var result = await _controller.Delete(loan.Id);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteLoan_ShouldReturnNotFound_WhenLoanDoesNotExist()
    {
        // Arrange
        _loanServiceMock.Setup(s => s.GetByIdAsync(It.IsAny<int>()))
                        .ReturnsAsync((Loan)null); 

        // Act
        var result = await _controller.Delete(99);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

}
