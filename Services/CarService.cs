using CarInsurance.Api.Data;
using CarInsurance.Api.Dtos;
using Microsoft.EntityFrameworkCore;
using CarInsurance.Api.Models;

namespace CarInsurance.Api.Services;

public class CarService(AppDbContext db)
{
    private readonly AppDbContext _db = db;

    public async Task<bool> CarExistsAsync(long carId)
    {
        return await _db.Cars.AnyAsync(c => c.Id == carId);
    }
    
    public async Task<List<CarDto>> ListCarsAsync()
    {
        return await _db.Cars.Include(c => c.Owner)
            .Select(c => new CarDto(c.Id, c.Vin, c.Make, c.Model, c.YearOfManufacture,
                                    c.OwnerId, c.Owner.Name, c.Owner.Email))
            .ToListAsync();
    }

    public async Task<bool> IsInsuranceValidAsync(long carId, DateOnly date)
    {
        var carExists = await _db.Cars.AnyAsync(c => c.Id == carId);
        if (!carExists) throw new KeyNotFoundException($"Car {carId} not found");

        return await _db.Policies.AnyAsync(p => p.CarId == carId && p.StartDate <= date && (p.EndDate == null || p.EndDate >= date));
    }

    public async Task<ClaimDto> AddClaimAsync(long carId, ClaimCreateRequest request)
    {
        var carExists = await _db.Cars.AnyAsync(c => c.Id == carId);
        if (!carExists) throw new KeyNotFoundException($"Car {carId} not found");

        var claim = new Claim
        {
            CarId = carId,
            ClaimDate = request.ClaimDate,
            Description = request.Description,
            Amount = request.Amount
        };

        _db.Claims.Add(claim);
        await _db.SaveChangesAsync();

        return new ClaimDto(
            claim.Id,
            claim.CarId,
            claim.ClaimDate,
            claim.Description,
            claim.Amount
        );
    }

    public async Task<List<CarHistoryDto>> GetCarHistoryAsync(long carId)
    {
        var carExists = await _db.Cars.AnyAsync(c => c.Id == carId);
        if (!carExists) throw new KeyNotFoundException($"Car {carId} not found");

        var policies = await _db.Policies.Where(p => p.CarId == carId).Select(p => new CarHistoryDto("Policy", p.StartDate, p.EndDate, p.Provider, null)).ToListAsync();
        var claims = await _db.Claims.Where(c => c.CarId == carId).Select(c => new CarHistoryDto("Claim", c.ClaimDate, null, c.Description, c.Amount)).ToListAsync();

        var timeline = policies.Concat(claims).OrderBy(e => e.StartDate).ToList();

        return timeline;
    }
}
