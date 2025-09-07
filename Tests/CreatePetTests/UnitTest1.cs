using System.ComponentModel.DataAnnotations;
using API.Controllers;
using Infrastructure.Postgres.Scaffolding;
using Microsoft.AspNetCore.Components;
using Service;

namespace Tests.CreatePetTests;

public class UnitTest1(PetService petService, MyDbContext ctx)
{

    //Happy path test
    [Fact]
    public async Task CreatePet_ShouldSuccessfullyCreatePet_WhenNoDataViolationsOccur()
    {
        //Arrange
        var myValidRequestDto = new CreatePetRequestDto(name: "Bob");
        Assert.Equal(ctx.Pets.Count(), 0);


        //Act
        var result = await petService.CreatePet(myValidRequestDto);

        //Assert
        Assert.Equal(result.Name, "Bob");
        Assert.Equal(ctx.Pets.Count(), 1);
        Assert.Equal(3, result.Age);
    }
    [Fact]
    public async Task DeletePet_ShouldSuccessfullyDeletePet_IfPetExists()
    {

        var myTestId = Guid.NewGuid().ToString();
        var testPet = new Pet();
        ctx.Pets.Add(testPet);
        await ctx.SaveChangesAsync();
    }

[Fact]
public async Task DeletePet_ShouldThrowError_WhenPetDoenstExit()
    {
        await Assert.ThrowsAnyAsync<KeyNotFoundException>(
            async () =>  petService.DeletePet(
                Guid.NewGuid().ToString()));
    }
    public async Task CreatePetShouldInsertAndReturnPet()
    {
        //Arrange
        using var context = TestDbContextFactory.CreateInMemoryContext();
        var petService = new PetService(context);
        
        var request = new CreatePetRequestDto
        {
            Name = "Buddy",
            Age = 3
        };

        
        //Act
        var result = await petService.CreatePet(myValidRequestDto);
        
        //Assert
        Assert.Equal(result.Name, "Bob");
        Assert.Equal(ctx.Pets.Count(), 1);
    }
    
    //Sad path test
    [Theory]
    [InlineData("Bo")]
    [InlineData("B")]
    [InlineData("")]
    public async Task CreatePet_ShouldThrowException_WhenDataValidationViolationOccurs(string name)
    {
        await Assert.ThrowsAnyAsync<ValidationException>(
            async() => await petService.CreatePet(new CreatePetRequestDto(name)));

    }
    

}
