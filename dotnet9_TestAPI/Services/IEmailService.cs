namespace dotnet9_TestAPI.Services
{
    // The contract that allows us to substitute a fake service during testing
    public interface IEmailService
    {
        Task<bool> SendBookingConfirmationEmailAsync(string recipientEmail, string recipientName, int bookingId, string checkIn, string checkOut, string roomDetails, string totalPaidHkd);
    }

}
