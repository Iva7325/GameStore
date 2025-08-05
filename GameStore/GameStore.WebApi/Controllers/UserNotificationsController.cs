using GameStore.Data.AzureBlob.NotificationService;
using GameStore.Data.AzureBlob.NotificationService.AzureServiceBus;
using GameStore.Data.AzureBlob.NotificationService.Email;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.WebApi.Controllers;
[Route("Users")]
[ApiController]
#pragma warning disable S6960 // Controllers should not have mixed responsibilities
public class UserNotificationsController(
#pragma warning restore S6960 // Controllers should not have mixed responsibilities
    INotificationMethodService notificationMethodService,
    IEmailNotificationService emailNotificationService,
    IEmailQueuePublisher emailQueuePublisher) : ControllerBase
{
    private readonly INotificationMethodService _notificationMethodService = notificationMethodService;
    private readonly IEmailNotificationService _emailNotificationService = emailNotificationService;
    private readonly IEmailQueuePublisher _emailQueuePublisher = emailQueuePublisher;

    [HttpGet("notifications")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<string>))]
    public IActionResult GetAvailableNotificationMethods()
    {
        var methods = _notificationMethodService.GetAvailableMethods();
        return Ok(methods);
    }

    [HttpPost("notifications/email")]
    public async Task<IActionResult> SendEmailNotification([FromBody] EmailNotificationMessage request)
    {
        try
        {
            await _emailNotificationService.SendEmailAsync(request);
        }
        catch (Exception ex)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                $"Error sending email: {ex.Message}");
        }

        return Ok();
    }

    [HttpPost("email")]
    public async Task<IActionResult> SendEmailAsync([FromBody] EmailNotificationMessage emailMessage, CancellationToken cancellationToken)
    {
        try
        {
            await _emailQueuePublisher.QueueEmailAsync(emailMessage, cancellationToken);
            return Accepted("Email has been queued for sending.");
        }
        catch (Exception ex)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                $"Error sending email: {ex.Message}");
        }
    }
}