
using KaijuCatalogWeb.Domain;
using KaijuCatalogWeb.Repositories;
using KaijuCatalogWeb.Services;
using Moq;

namespace KaijuCatalog.Tests;

public class KaijuServiceTests
{
    private readonly Mock<IKaijuRepository> _repositoryMock;
    private readonly KaijuService _service;

    public KaijuServiceTests()
    {
        _repositoryMock = new Mock<IKaijuRepository>();
        _service = new KaijuService(_repositoryMock.Object);
    }

    [Fact]
    public void Register_KaijuNuevo_LoGuarda()
    {
        // Arrange
        var kaiju = new Kaiju(1, "Godzilla", 120, 90000, "Alto");

        _repositoryMock
            .Setup(r => r.GetById(1))
            .Returns((Kaiju?)null);

        // Act
        _service.Register(kaiju);

        // Assert
        _repositoryMock.Verify(
            r => r.Add(kaiju),
            Times.Once);
    }

    [Fact]
    public void Register_IdExistente_LanzaExcepcion()
    {
        // Arrange
        var kaiju = new Kaiju(1, "Godzilla", 120, 90000, "Alto");

        _repositoryMock
            .Setup(r => r.GetById(1))
            .Returns(kaiju);

        // Act y Assert
        Assert.Throws<InvalidOperationException>(
            () => _service.Register(kaiju));

        _repositoryMock.Verify(
            r => r.Add(It.IsAny<Kaiju>()),
            Times.Never);
    }

    [Fact]
    public void FindById_IdValido_DevuelveKaiju()
    {
        // Arrange
        var esperado = new Kaiju(1, "Godzilla", 120, 90000, "Alto");

        _repositoryMock
            .Setup(r => r.GetById(1))
            .Returns(esperado);

        // Act
        var resultado = _service.FindById(1);

        // Assert
        Assert.Equal(esperado, resultado);
    }

    [Fact]
    public void FindById_IdNoPositivo_LanzaExcepcion()
    {
        Assert.Throws<ArgumentException>(
            () => _service.FindById(0));

        _repositoryMock.Verify(
            r => r.GetById(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public void GetAll_DevuelveKaijusDelRepositorio()
    {
        // Arrange
        var kaijus = new List<Kaiju>
        {
            new(1, "Godzilla", 120, 90000, "Alto"),
            new(2, "Mothra", 25, 15000, "Medio")
        };

        _repositoryMock
            .Setup(r => r.GetAll())
            .Returns(kaijus);

        // Act
        var resultado = _service.GetAll();

        // Assert
        Assert.Equal(2, resultado.Count());
        _repositoryMock.Verify(r => r.GetAll(), Times.Once);
    }
    [Fact]
    public void Update_KaijuExistente_ActualizaSusDatos()
    {
        // Arrange
        var kaiju = new Kaiju(1, "Godzilla", 120, 90000, "Alto");

        _repositoryMock
            .Setup(r => r.GetById(1))
            .Returns(kaiju);

        // Act
        _service.Update(1, "Godzilla Final", 150, 95000, "Extremo");

        // Assert
        Assert.Equal("Godzilla Final", kaiju.Name);
        Assert.Equal(150, kaiju.Height);
        Assert.Equal(95000, kaiju.Weight);
        Assert.Equal("Extremo", kaiju.ThreatLevel);

        _repositoryMock.Verify(
            r => r.Update(kaiju),
            Times.Once);
    }

    [Fact]
    public void Update_KaijuInexistente_LanzaExcepcion()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetById(99))
            .Returns((Kaiju?)null);

        // Act y Assert
        Assert.Throws<InvalidOperationException>(
            () => _service.Update(99, "Nuevo", 100, 50000, "Alto"));

        _repositoryMock.Verify(
            r => r.Update(It.IsAny<Kaiju>()),
            Times.Never);
    }

    [Fact]
    public void Delete_KaijuExistente_LoElimina()
    {
        // Arrange
        var kaiju = new Kaiju(1, "Godzilla", 120, 90000, "Alto");

        _repositoryMock
            .Setup(r => r.GetById(1))
            .Returns(kaiju);

        // Act
        _service.Delete(1);

        // Assert
        _repositoryMock.Verify(
            r => r.Delete(1),
            Times.Once);
    }

    [Fact]
    public void Delete_KaijuInexistente_LanzaExcepcion()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetById(99))
            .Returns((Kaiju?)null);

        // Act y Assert
        Assert.Throws<InvalidOperationException>(
            () => _service.Delete(99));

        _repositoryMock.Verify(
            r => r.Delete(It.IsAny<int>()),
            Times.Never);
    }
}
