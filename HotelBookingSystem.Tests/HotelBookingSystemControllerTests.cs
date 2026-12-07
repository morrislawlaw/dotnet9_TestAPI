using System;
using System.Threading.Tasks;
using Anderson_Road.Models;
using dotnet9_TestAPI.Controllers;
using dotnet9_TestAPI.Models;
using dotnet9_TestAPI.Services;
using HotelBookingSystem.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace HotelBookingSystem.Tests
{
    public class HotelBookingSystemControllerTests
    {
        [Fact]
        public async Task CheckRoomAvailability_ReturnsBadRequest_WhenCheckOutIsBeforeCheckIn()
        {
            // 1. ARRANGE
            var mockBookingService = new Mock<IBookingService>();
            var options = new DbContextOptionsBuilder<HotelBookingSystemDbContext>()
                .UseInMemoryDatabase(databaseName: "Test_Controller_Dates_Db")
                .Options;

            using var context = new HotelBookingSystemDbContext(options);

            var controller = new HotelBookingSystemController(context, mockBookingService.Object);

            var invalidDto = new RoomAvailabilityInputDto
            {
                HotelID = 1,
                CheckInDate = new DateOnly(2026, 8, 10),
                CheckOutDate = new DateOnly(2026, 8, 5) // Invalid: Check-out is BEFORE check-in!
            };

            // 2. ACT
            var actionResult = await controller.CheckRoomAvailability(invalidDto);

            // 3. ASSERT
            var objectResult = Assert.IsType<BadRequestObjectResult>(actionResult.Result);

            // Verify that IBookingService was NEVER called because validation caught the error first
            mockBookingService.Verify(s => s.CheckRoomAvailabilityAsync(
                It.IsAny<int?>(), It.IsAny<DateOnly>(), It.IsAny<DateOnly>(), It.IsAny<int?>()),
                Times.Never);
        }
    }
}

