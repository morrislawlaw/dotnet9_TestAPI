using dotnet9_TestAPI.Models;

namespace dotnet9_TestAPI.Services
{
    public interface IBookingService
    {
        // 1. Create Booking
        Task<BookingCreationResultDto?> CreateBookingAsync(
            int customerId, DateOnly checkIn, DateOnly checkOut, string roomIdsCsv, bool paymentSuccess = true);

        // 2. Cancel Booking
        Task<OperationResultDto> CancelBookingAsync(int bookingId, string? reason = null);

        // 3. Check Room Availability
        Task<List<RoomAvailabilityDto>> CheckRoomAvailabilityAsync(
            int? hotelId, DateOnly checkIn, DateOnly checkOut, int? roomTypeId = null);

        // 3.5 Get Available Hotels List
        Task<List<AvailableHotelQueryResultDto>> GetAvailableHotelsListAsync(
            DateOnly checkIn, DateOnly checkOut, int guests);

        // 4. Check-In Booking
        Task<OperationResultDto> CheckInBookingAsync(int bookingId);

        // 5. Check-Out Booking
        Task<OperationResultDto> CheckOutBookingAsync(int bookingId);

        // 6. Update Booking
        Task<BookingDetailsDto?> UpdateBookingAsync(
            int bookingId,
            DateOnly? newCheckIn = null,
            DateOnly? newCheckOut = null,
            string? newRoomIdsCsv = null,
            string? newStatus = null);

        // 7. Get Booking Details
        Task<BookingDetailsDto?> GetBookingDetailsAsync(int bookingId);

        // 8. Reports & Views
        IQueryable<BookingReportDto> GetBookingReport();

        Task<List<BookingReportDto>> GetBookingReportListAsync(
            string? statusFilter = null, DateOnly? fromDate = null, DateOnly? toDate = null);

        // 9. Validation Helpers
        Task<bool> BookingIDExists(int id);
    }
}
