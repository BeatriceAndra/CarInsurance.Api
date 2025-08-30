using CarInsurance.Api.Dtos;
using CarInsurance.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CarInsurance.Api.Controllers;

[ApiController]
[Route("api")]
public class CarsController(CarService service) : ControllerBase
{
    private readonly CarService _service = service;

    [HttpGet("cars")]
    public async Task<ActionResult<List<CarDto>>> GetCars()
        => Ok(await _service.ListCarsAsync());

    [HttpGet("cars/{carId:long}/insurance-valid")]
    public async Task<ActionResult<InsuranceValidityResponse>> IsInsuranceValid(long carId, [FromQuery] string date)
    {
        var carExists = await _service.CarExistsAsync(carId);
        if (!carExists){
            return NotFound($"Car {carId} not found");
        }
        if (!DateOnly.TryParse(date, out var parsed))
            return BadRequest("Invalid date format. Use YYYY-MM-DD.");

        if(parsed.Year < 1900 || parsed.Year > 2100)
            return BadRequest("Year is out of range.");

        if(parsed.Month < 1 || parsed.Month > 12)
            return BadRequest("Month must be between 1 and 12.");

        if(parsed.Day <1 || parsed.Day > DateTime.DaysInMonth(parsed.Year, parsed.Month))
            return BadRequest("Wrong day for selected month.");

        try
        {
            var valid = await _service.IsInsuranceValidAsync(carId, parsed);
            return Ok(new InsuranceValidityResponse(carId, parsed.ToString("yyyy-MM-dd"), valid));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost("cars/{carId:long}/claims")]

    public async Task<ActionResult<ClaimDto>> AddClaim(long carId, [FromBody] ClaimCreateRequest request)
    {
        try
        {
            var claim = await _service.AddClaimAsync(carId, request);
            return CreatedAtAction(nameof(AddClaim), new {carId = carId, claimId = claim.Id}, claim);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpGet("cars/{carId:long}/history")]

    public async Task<ActionResult<CarHistoryDto>> GetCarHistory(long carId)
    {
        try
        {
            var history = await _service.GetCarHistoryAsync(carId);
            return Ok(history);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
