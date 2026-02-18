using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;

namespace Tesingfile
{
    // -------------------- MODEL --------------------
    public class Flight
    {
        public int FlightId { get; set; }
        public int AvailableSeats { get; set; }
        public string FlightName { get; set; }
    }

    // -------------------- REPOSITORY --------------------
    public interface IFlightRepository
    {
        List<Flight> GetAllFlights();
        Flight GetFlightById(int id);
        void AddFlight(Flight flight);
        void DeleteFlight(int id);
    }

    // -------------------- CONTROLLER --------------------
    public class FlightController
    {
        private readonly IFlightRepository _repo;

        public FlightController(IFlightRepository repo)
        {
            _repo = repo;
        }

        public List<Flight> Dashboard()
        {
            return _repo.GetAllFlights();
        }

        public bool Book(int flightId, int seats)
        {
            var flight = _repo.GetFlightById(flightId);

            if (flight == null)
                return false;

            if (flight.AvailableSeats < seats)
                return false;

            flight.AvailableSeats -= seats;
            return true;
        }

        public void AddFlight(Flight flight)
        {
            _repo.AddFlight(flight);
        }

        public void Delete(int id)
        {
            _repo.DeleteFlight(id);
        }
    }

    // -------------------- TEST CLASS --------------------
    [TestClass]
    public class UnitTest1
    {
        private Mock<IFlightRepository> mockRepo;
        private FlightController controller;

        [TestInitialize]
        public void Setup()
        {
            mockRepo = new Mock<IFlightRepository>();
            controller = new FlightController(mockRepo.Object);
        }

        // 1️⃣ Dashboard Returns Flights
        [TestMethod]
        public void Dashboard_ReturnsFlightList()
        {
            mockRepo.Setup(r => r.GetAllFlights())
                    .Returns(new List<Flight> { new Flight(), new Flight() });

            var result = controller.Dashboard();

            Assert.AreEqual(2, result.Count);
        }

        // 2️⃣ Book Success
        [TestMethod]
        public void Book_ValidSeats_ReturnsTrue()
        {
            var flight = new Flight { FlightId = 1, AvailableSeats = 10 };

            mockRepo.Setup(r => r.GetFlightById(1)).Returns(flight);

            var result = controller.Book(1, 3);

            Assert.IsTrue(result);
        }

        // 3️⃣ Book Reduces Seats
        [TestMethod]
        public void Book_ReducesSeatCount()
        {
            var flight = new Flight { FlightId = 1, AvailableSeats = 10 };

            mockRepo.Setup(r => r.GetFlightById(1)).Returns(flight);

            controller.Book(1, 4);

            Assert.AreEqual(6, flight.AvailableSeats);
        }

        // 4️⃣ Book Not Enough Seats
        [TestMethod]
        public void Book_NotEnoughSeats_ReturnsFalse()
        {
            var flight = new Flight { FlightId = 1, AvailableSeats = 2 };

            mockRepo.Setup(r => r.GetFlightById(1)).Returns(flight);

            var result = controller.Book(1, 5);

            Assert.IsFalse(result);
        }

        // 5️⃣ Book Flight Not Found
        [TestMethod]
        public void Book_FlightNotFound_ReturnsFalse()
        {
            mockRepo.Setup(r => r.GetFlightById(1)).Returns((Flight)null);

            var result = controller.Book(1, 2);

            Assert.IsFalse(result);
        }

        // 6️⃣ Add Flight Calls Repository
        [TestMethod]
        public void AddFlight_CallsRepository()
        {
            var flight = new Flight();

            controller.AddFlight(flight);

            mockRepo.Verify(r => r.AddFlight(It.IsAny<Flight>()), Times.Once);
        }

        // 7️⃣ Delete Flight Calls Repository
        [TestMethod]
        public void DeleteFlight_CallsRepository()
        {
            controller.Delete(1);

            mockRepo.Verify(r => r.DeleteFlight(1), Times.Once);
        }

        // 8️⃣ Dashboard Empty List
        [TestMethod]
        public void Dashboard_ReturnsEmptyList()
        {
            mockRepo.Setup(r => r.GetAllFlights())
                    .Returns(new List<Flight>());

            var result = controller.Dashboard();

            Assert.AreEqual(0, result.Count);
        }

        // 9️⃣ Book Exact Seat Count
        [TestMethod]
        public void Book_ExactSeatCount_ReturnsTrue()
        {
            var flight = new Flight { FlightId = 1, AvailableSeats = 5 };

            mockRepo.Setup(r => r.GetFlightById(1)).Returns(flight);

            var result = controller.Book(1, 5);

            Assert.IsTrue(result);
            Assert.AreEqual(0, flight.AvailableSeats);
        }

        // 🔟 Multiple Booking Reduces Correctly
        [TestMethod]
        public void Book_MultipleTimes_ReducesCorrectly()
        {
            var flight = new Flight { FlightId = 1, AvailableSeats = 10 };

            mockRepo.Setup(r => r.GetFlightById(1)).Returns(flight);

            controller.Book(1, 2);
            controller.Book(1, 3);

            Assert.AreEqual(5, flight.AvailableSeats);
        }
    }
}
