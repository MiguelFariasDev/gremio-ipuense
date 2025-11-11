using GremioDeIpu.Domain.Enums;

namespace GremioDeIpu.Application.DTO.Request.Parking;

public record ParkingStatsFilterRequest(
    DateTime From,          
    DateTime? To,            
    string Plate,           
    VehicleType? VehicleType,  
    PaymentMethod? PaymentMethod   
);