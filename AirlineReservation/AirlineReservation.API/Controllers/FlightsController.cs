using AirlineReservation.Application.Queries.GetFlights;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineReservation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FlightsController : ControllerBase
{
    private readonly IMediator _mediator;

    public FlightsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Rechercher des vols
    /// </summary>
    /// <param name="origin">Ville de départ (optionnel)</param>
    /// <param name="destination">Ville de destination (optionnel)</param>
    /// <param name="departureDate">Date de départ (optionnel)</param>
    /// <returns>Liste des vols disponibles</returns>
    [HttpGet]
    public async Task<IActionResult> GetFlights(
        [FromQuery] string? origin = null,
        [FromQuery] string? destination = null,
        [FromQuery] DateTime? departureDate = null)
    {
        try
        {
            var query = new GetFlightsQuery(origin, destination, departureDate);
            var flights = await _mediator.Send(query);
            return Ok(flights);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Une erreur est survenue lors de la recherche des vols", error = ex.Message });
        }
    }
}

