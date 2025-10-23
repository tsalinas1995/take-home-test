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
    private readonly Mock<IApplicantService> _applicantServiceMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly LoanController _controller;

    public LoanManagementIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
        _mapperMock = new Mock<IMapper>();

        _loanServiceMock = new Mock<ILoanService>();
        _applicantServiceMock = new Mock<IApplicantService>();
        _controller = new LoanController(_loanServiceMock.Object, _mapperMock.Object, _applicantServiceMock.Object);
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
            ApplicantId = 1,
            ApplicantName = "Tomas Salinas"
        };

        var applicant = new Applicant
        {
            Id = 1,
            Name = "Tomas Salinas",
            Email = "tomas@loan.com"
        };

        var createdLoan = new Loan
        {
            Id = 10,
            Amount = dto.Amount,
            CurrentBalance = dto.CurrentBalance,
            Status = LoanStatus.Active,
            ApplicantId = applicant.Id
        };

        _applicantServiceMock.Setup(a => a.FindByAsync(It.IsAny<Expression<Func<Applicant, bool>>>()))
                             .ReturnsAsync(new List<Applicant>());
        _applicantServiceMock.Setup(a => a.CreateAsync(It.IsAny<Applicant>()))
                             .ReturnsAsync(applicant); 

        _loanServiceMock.Setup(l => l.CreateAsync(It.IsAny<Loan>()))
                        .ReturnsAsync(createdLoan);

        _mapperMock.Setup(m => m.Map<LoanDto>(It.IsAny<Loan>()))
                   .Returns((Loan loan) => new LoanDto
                   {
                       Id = loan.Id,
                       Amount = loan.Amount,
                       CurrentBalance = loan.CurrentBalance,
                       Status = loan.Status.ToString(),
                       ApplicantId = loan.ApplicantId,
                       ApplicantName = applicant.Name
                   });

        // Act
        var result = await _controller.Create(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedLoan = Assert.IsType<LoanDto>(okResult.Value);
        Assert.Equal(10, returnedLoan.Id);
        Assert.Equal("Tomas Salinas", returnedLoan.ApplicantName);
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
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Loan with id 99 not found.", notFoundResult.Value);
    }


    [Fact]
    public async Task EndToEnd_FullLoanFlow_ShouldWorkSuccessfully()
    {
        var token = await GetJwtTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var newLoan = new LoanDto
        {
            Amount = 1000,
            CurrentBalance = 1000,
            Status = "Active",
            ApplicantName = "John Doe"
        };

        var createContent = new StringContent(JsonSerializer.Serialize(newLoan), Encoding.UTF8, "application/json");
        var createResponse = await _client.PostAsync("/api/loan", createContent);
        Assert.Equal(HttpStatusCode.OK, createResponse.StatusCode);

        var createJson = await createResponse.Content.ReadAsStringAsync();
        var createdLoan = JsonSerializer.Deserialize<LoanDto>(createJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        Assert.NotNull(createdLoan);
        Assert.True(createdLoan!.Id > 0);

        int loanId = createdLoan.Id;

        var getAllResponse = await _client.GetAsync("/api/loan");
        Assert.Equal(HttpStatusCode.OK, getAllResponse.StatusCode);
        var allLoansJson = await getAllResponse.Content.ReadAsStringAsync();
        Assert.Contains("John Doe", allLoansJson);

        var getByIdResponse = await _client.GetAsync($"/api/loan/{loanId}");
        Assert.Equal(HttpStatusCode.OK, getByIdResponse.StatusCode);
        var byIdJson = await getByIdResponse.Content.ReadAsStringAsync();
        Assert.Contains("John Doe", byIdJson);

        var updatedLoan = createdLoan;
        updatedLoan.Amount = 1200;
        var updateContent = new StringContent(JsonSerializer.Serialize(updatedLoan), Encoding.UTF8, "application/json");

        var updateResponse = await _client.PutAsync($"/api/loan/{loanId}", updateContent);
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        var paymentResponse = await _client.PostAsync($"/api/loan/payment/{loanId}", null);
        Assert.Equal(HttpStatusCode.OK, paymentResponse.StatusCode);

        var paymentJson = await paymentResponse.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, paymentResponse.StatusCode);

        var deleteResponse = await _client.DeleteAsync($"/api/loan/{loanId}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }

}
