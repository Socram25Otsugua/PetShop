using System.ComponentModel.DataAnnotations;
using Infrastructure.Postgres.Scaffolding;
using Service;

namespace API.Controllers;

public class PetService(MyDbContext ctx)
{
    public async Task<Pet> CreatePet(CreatePetRequestDto dto)
    {
        Validator.ValidateObject(dto, 
            new ValidationContext(dto),
            true);
        
        var pet = new Pet()
        {
            CreatedAt = DateTime.UtcNow,
            Id = Guid.NewGuid().ToString(),
            Name = dto.Name,
            Age =  dto.Age
        };
        ctx.Pets.Add(pet);
        await ctx.SaveChangesAsync();
        return pet;
    }

    public async Task<Pet> DeletePet(string id)
    {
        var pet = ctx.Pets.FirstOrDefault(p => p.Id == id);
            throw new KeyNotFoundException("No Pet found with the specified id");
            
        ctx.Pets.Remove(pet);
        await ctx.SaveChangesAsync();
        return pet;
    }

    public async Task<Pet> UpdatePet(CreatePetRequestDto dto, string id)
    {
        
        Validator.ValidateObject(dto, new ValidationContext(dto));
        var pet = ctx.Pets.FirstOrDefault(p => p.Id == id);
        
        pet.Name = dto.Name;

        await ctx.SaveChangesAsync();
        return pet;


    }
}