using System;
using Xunit;

namespace GtMotive.Estimate.Microservice.Domain.Vehicles
{
    /// <summary>
    /// Unit tests for the <see cref="Vehicle"/> entity.
    /// </summary>
    public sealed class VehicleTests
    {
        private const string ValidLicensePlate = "ABC-1234";
        private const string ValidBrand = "Toyota";
        private const string ValidModel = "Corolla";
        private static readonly DateOnly ValidManufactureDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-2));

        /// <summary>
        /// Verifies that a Vehicle instance is created successfully when all constructor parameters are valid.
        /// This test ensures the entity properly initializes all properties with the provided values.
        /// </summary>
        [Fact]
        public void ConstructorWithValidParametersCreatesVehicleSuccessfully()
        {
            // Arrange
            var id = Guid.NewGuid();
            var manufactureDate = ValidManufactureDate;

            // Act
            var vehicle = new Vehicle(id, manufactureDate, ValidLicensePlate, ValidBrand, ValidModel);

            // Assert
            Assert.NotNull(vehicle);
            Assert.Equal(id, vehicle.Id);
            Assert.Equal(manufactureDate, vehicle.ManufactureDate);
            Assert.Equal(ValidLicensePlate, vehicle.LicensePlate);
            Assert.Equal(ValidBrand, vehicle.Brand);
            Assert.Equal(ValidModel, vehicle.Model);
        }

        /// <summary>
        /// Verifies that attempting to create a Vehicle with an empty GUID (Guid.Empty) throws an ArgumentException.
        /// This ensures that every vehicle must have a valid, non-empty identifier.
        /// </summary>
        [Fact]
        public void ConstructorWithEmptyIdThrowsArgumentException()
        {
            // Arrange
            var emptyId = Guid.Empty;

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                new Vehicle(emptyId, ValidManufactureDate, ValidLicensePlate, ValidBrand, ValidModel));

            Assert.Equal("id", exception.ParamName);
            Assert.Contains("Vehicle ID cannot be empty", exception.Message, StringComparison.Ordinal);
        }

        /// <summary>
        /// Verifies that attempting to create a Vehicle with an invalid license plate (null, empty, or whitespace)
        /// throws an ArgumentException. This test uses Theory with multiple test cases to validate different invalid inputs.
        /// </summary>
        /// <param name="invalidLicensePlate">The invalid license plate value to test.</param>
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void ConstructorWithInvalidLicensePlateThrowsArgumentException(string invalidLicensePlate)
        {
            // Arrange
            var id = Guid.NewGuid();

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                new Vehicle(id, ValidManufactureDate, invalidLicensePlate, ValidBrand, ValidModel));

            Assert.Equal("licensePlate", exception.ParamName);
            Assert.Contains("License plate cannot be empty", exception.Message, StringComparison.Ordinal);
        }

        /// <summary>
        /// Verifies that attempting to create a Vehicle with an invalid brand (null, empty, or whitespace)
        /// throws an ArgumentException. This test validates the required nature of the brand property.
        /// </summary>
        /// <param name="invalidBrand">The invalid brand value to test.</param>
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void ConstructorWithInvalidBrandThrowsArgumentException(string invalidBrand)
        {
            // Arrange
            var id = Guid.NewGuid();

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                new Vehicle(id, ValidManufactureDate, ValidLicensePlate, invalidBrand, ValidModel));

            Assert.Equal("brand", exception.ParamName);
            Assert.Contains("Brand cannot be empty", exception.Message, StringComparison.Ordinal);
        }

        /// <summary>
        /// Verifies that attempting to create a Vehicle with an invalid model (null, empty, or whitespace)
        /// throws an ArgumentException. This test ensures that the model property is required.
        /// </summary>
        /// <param name="invalidModel">The invalid model value to test.</param>
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void ConstructorWithInvalidModelThrowsArgumentException(string invalidModel)
        {
            // Arrange
            var id = Guid.NewGuid();

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                new Vehicle(id, ValidManufactureDate, ValidLicensePlate, ValidBrand, invalidModel));

            Assert.Equal("model", exception.ParamName);
            Assert.Contains("Model cannot be empty", exception.Message, StringComparison.Ordinal);
        }

        /// <summary>
        /// Verifies that attempting to create a Vehicle with a manufacture date older than 5 years
        /// throws an InvalidOperationException. This test validates the business rule that prevents
        /// registering vehicles older than 5 years in the system.
        /// </summary>
        [Fact]
        public void ConstructorWithManufactureDateOlderThan5YearsThrowsInvalidOperationException()
        {
            // Arrange
            var id = Guid.NewGuid();
            var oldManufactureDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-5).AddDays(-1));

            // Act & Assert
            var exception = Assert.Throws<DomainException>(() =>
                new Vehicle(id, oldManufactureDate, ValidLicensePlate, ValidBrand, ValidModel));

            Assert.Contains("Vehicles older than 5 years cannot be created", exception.Message, StringComparison.Ordinal);
        }
    }
}
