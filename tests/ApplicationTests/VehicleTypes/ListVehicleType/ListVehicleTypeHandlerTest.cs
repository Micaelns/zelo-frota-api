using Application.Contracts.Abstractions.VehicleTypes;
using Application.DTO.VehicleType;
using Application.UseCases.VehicleTypes.ListVehicleType;
using Microsoft.Extensions.Logging;
using Moq;

namespace ApplicationTests.VehicleTypes.ListVehicleType;

public class ListVehicleTypeHandlerTest
{
    private readonly CancellationToken _cancellationToken = new();
    private readonly Mock<IVehicleTypeQuery> _mockQuery;
    private readonly Mock<ILogger<ListVehicleTypeHandler>> _loggerMock;

    public ListVehicleTypeHandlerTest()
    {
        _cancellationToken = new CancellationToken();
        _mockQuery = new Mock<IVehicleTypeQuery>();
        _loggerMock = new Mock<ILogger<ListVehicleTypeHandler>>();
    }

    [Fact]
    public async Task Handler_WithAnyErrorToList_ReturnResultFailure()
    {
        var query = new ListVehicleTypeQuery() { Page = 1, Take = 10 };
        var listVehicleTypeHandler = new ListVehicleTypeHandler(_mockQuery.Object, _loggerMock.Object);
        _mockQuery.Setup(repo => repo.AllAsync(It.IsAny<int>(), It.IsAny<int>())).ThrowsAsync(new Exception("Erro inesperado"));

        var result = await listVehicleTypeHandler.Handle(query, _cancellationToken);

        Assert.NotNull(result.Error);
        _mockQuery.Verify(repo => repo.AllAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task Handler_WithValidParams_ReturnResultSuccess()
    {
        var query = new ListVehicleTypeQuery() { Page = 1, Take = 10 };
        var listVehicleHandler = new ListVehicleTypeHandler(_mockQuery.Object, _loggerMock.Object);
        var validVehicleTypes = new List<VehicleTypeDTO>() { new(), new() };
        int totalItems = 2;
        _mockQuery.Setup(repo => repo.AllAsync(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync((validVehicleTypes, totalItems));

        var result = await listVehicleHandler.Handle(query, _cancellationToken);

        Assert.Null(result.Error);
        Assert.True(result.IsSuccess);
        _mockQuery.Verify(repo => repo.AllAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
    }
}
