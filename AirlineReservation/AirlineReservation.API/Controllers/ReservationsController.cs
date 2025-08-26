using AirlineReservation.Application.Commands.CancelReservation;
using AirlineReservation.Application.Commands.CreateReservation;
using AirlineReservation.Application.Queries.GetReservation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AirlineReservation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReservationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Créer une nouvelle réservation
    /// </summary>
    /// <param name="command">Détails de la réservation</param>
    /// <returns>Réservation créée</returns>
    [HttpPost]
    public async Task<IActionResult> CreateReservation([FromBody] CreateReservationCommand command)
    {
        try
        {
            var reservation = await _mediator.Send(command);
            return CreatedAtAction(
                nameof(GetReservation), 
                new { reservationNumber = reservation.ReservationNumber }, 
                reservation);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Une erreur est survenue lors de la création de la réservation", error = ex.Message });
        }
    }

    /// <summary>
    /// Récupérer une réservation par son numéro
    /// </summary>
    /// <param name="reservationNumber">Numéro de réservation</param>
    /// <returns>Détails de la réservation</returns>
    [HttpGet("{reservationNumber}")]
    public async Task<IActionResult> GetReservation(string reservationNumber)
    {
        try
        {
            var query = new GetReservationQuery(reservationNumber);
            var reservation = await _mediator.Send(query);
            
            if (reservation == null)
                return NotFound(new { message = "Réservation non trouvée" });

            return Ok(reservation);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Une erreur est survenue lors de la récupération de la réservation", error = ex.Message });
        }
    }

    /// <summary>
    /// Annuler une réservation
    /// </summary>
    /// <param name="id">ID de la réservation</param>
    /// <returns>Résultat de l'annulation</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> CancelReservation(Guid id)
    {
        try
        {
            var command = new CancelReservationCommand(id);
            var result = await _mediator.Send(command);
            
            if (!result)
                return NotFound(new { message = "Réservation non trouvée" });

            return Ok(new { message = "Réservation annulée avec succès" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Une erreur est survenue lors de l'annulation de la réservation", error = ex.Message });
        }
    }
}

