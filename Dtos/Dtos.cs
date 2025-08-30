namespace CarInsurance.Api.Dtos;

public record CarDto(long Id, string Vin, string? Make, string? Model, int Year, long OwnerId, string OwnerName, string? OwnerEmail);
public record InsuranceValidityResponse(long CarId, string Date, bool Valid);

public record ClaimCreateRequest(DateOnly ClaimDate, string Description, decimal Amount);
public record ClaimDto(long Id, long CarId, DateOnly ClaimDate, string Description, decimal Amount);

public record CarHistoryDto(string Type, DateOnly StartDate, DateOnly? EndDate, string Text, decimal? Amount);
//Type is Policy or Claim
//StatDate(Policy) or Claimdate(Claim)
//EndDate is null for Claim
//Text is the Description for Claims or the Provider for Policies
//Amount is null for Policies 
