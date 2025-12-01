using Contracts.Interfaces;
using DTOs;
using Entities;
using Models;
using ModelToDto.Repositories;
using ModelToEntity.Managers;
using Moq;
using Services.Extensions;
using Sprache;
using System.Xml.Linq;


namespace Tests.ApplicationTests;

public class ManagerTests
{
    [Fact]
    public async Task Test_Seed_DtoToEntity()
    {
        var entity = new SeedEntity
        {
            Id = 1,
            Name = "Tomato",
            Quantity = 10.0f,
            GerminationTime = 7,
            Description = "A juicy red tomato seed.",
            VegetableId = null,
            ExpiryDate = new DateTime(2025, 11, 5, 10, 41, 32, DateTimeKind.Utc)
        };

        var dto = new SeedDto
        {
            Id = 1,
            Name = "Tomato",
            Quantity = 10.0f,
            GerminationTime = 7,
            Description = "A juicy red tomato seed.",
            VegetableId = null,
            ExpiryDate = new DateTime(2025, 11, 5, 10, 41, 32, DateTimeKind.Utc)
        };


        var mockSeedService = new Mock<ISeedRepository<SeedEntity, SeedEntity>>();

        mockSeedService.Setup(m => m.Create(It.IsAny<SeedEntity>())).ReturnsAsync(() => entity);

        SeedService sService = new SeedService(mockSeedService.Object);

        sService?.Create(dto);

        mockSeedService.Verify(store => store.Create(It.IsAny<SeedEntity>()), Times.Once);
    }
}