namespace C__Advanced_Session01
{
    using System;
    using System.Collections.Generic;

    namespace SmartDeliveryManagementSystem
    {
        // 4. ITrackable Interface
        public interface ITrackable
        {
            string GetTrackingStatus();
        }

        // 5. IInsurable Interface
        public interface IInsurable
        {
            decimal CalculateInsurance();
        }

        // Existing Assignment 03 Value/Address Type
        public sealed class DeliveryAddress
        {
            public string Street { get; }
            public string City { get; }
            public string Country { get; }

            public DeliveryAddress(string street, string city, string country)
            {
                if (string.IsNullOrWhiteSpace(street))
                    throw new ArgumentException("Street cannot be empty.", nameof(street));
                if (string.IsNullOrWhiteSpace(city))
                    throw new ArgumentException("City cannot be empty.", nameof(city));
                if (string.IsNullOrWhiteSpace(country))
                    throw new ArgumentException("Country cannot be empty.", nameof(country));

                Street = street.Trim();
                City = city.Trim();
                Country = country.Trim();
            }

            public override string ToString() => $"{Street}, {City}, {Country}";
        }

        // 1 & 2. Abstract Shipment Base Class (keeps Assignment 03 validation rules)
        public abstract class Shipment : ITrackable, IInsurable
        {
            private string _trackingCode = string.Empty;
            private string _description = string.Empty;
            private decimal _weight;
            private decimal _deliveryFee;
            private DeliveryAddress _destination = null!;

            protected Shipment(
                string trackingCode,
                string description,
                decimal weight,
                decimal deliveryFee,
                DeliveryAddress destination)
            {
                TrackingCode = trackingCode;
                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
                Destination = destination;
            }

            public string TrackingCode
            {
                get => _trackingCode;
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                        throw new ArgumentException("TrackingCode cannot be null or empty.", nameof(TrackingCode));
                    _trackingCode = value.Trim();
                }
            }

            public string Description
            {
                get => _description;
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                        throw new ArgumentException("Description cannot be null or empty.", nameof(Description));
                    _description = value.Trim();
                }
            }

            public decimal Weight
            {
                get => _weight;
                set
                {
                    if (value <= 0m)
                        throw new ArgumentOutOfRangeException(nameof(Weight), "Weight must be greater than zero.");
                    _weight = value;
                }
            }

            public decimal DeliveryFee
            {
                get => _deliveryFee;
                set
                {
                    if (value < 0m)
                        throw new ArgumentOutOfRangeException(nameof(DeliveryFee), "DeliveryFee cannot be negative.");
                    _deliveryFee = value;
                }
            }

            public DeliveryAddress Destination
            {
                get => _destination;
                set => _destination = value ?? throw new ArgumentNullException(nameof(Destination));
            }

            // Abstract members
            public abstract decimal EstimatedCost { get; }
            public abstract void PrintShipment();

            // Interface contracts
            public abstract string GetTrackingStatus();
            public abstract decimal CalculateInsurance();
        }

        // 3. StandardShipment
        public class StandardShipment : Shipment
        {
            private readonly string _trackingStatus;

            public StandardShipment(
                string trackingCode,
                string description,
                decimal weight,
                decimal deliveryFee,
                DeliveryAddress destination,
                string trackingStatus = "Ready.")
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                _trackingStatus = trackingStatus;
            }

            public override decimal EstimatedCost => DeliveryFee + (Weight * 10m);

            public override decimal CalculateInsurance() => EstimatedCost * 0.05m;

            public override string GetTrackingStatus() => $"Shipment {TrackingCode} is {_trackingStatus}";

            public override void PrintShipment()
            {
                Console.WriteLine("Standard Shipment");
                Console.WriteLine();
                Console.WriteLine($"Tracking Code : {TrackingCode}");
                Console.WriteLine($"Description   : {Description}");
                Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
                Console.WriteLine();
                Console.WriteLine("--------------------------------------------------");
            }
        }

        // 3. ExpressShipment
        public class ExpressShipment : Shipment
        {
            private decimal _extraFee;
            private readonly string _trackingStatus;

            public ExpressShipment(
                string trackingCode,
                string description,
                decimal weight,
                decimal deliveryFee,
                DeliveryAddress destination,
                decimal extraFee,
                string trackingStatus = "Out for Delivery.")
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                ExtraFee = extraFee;
                _trackingStatus = trackingStatus;
            }

            public decimal ExtraFee
            {
                get => _extraFee;
                set
                {
                    if (value < 0m)
                        throw new ArgumentOutOfRangeException(nameof(ExtraFee), "ExtraFee cannot be negative.");
                    _extraFee = value;
                }
            }

            public override decimal EstimatedCost => DeliveryFee + (Weight * 10m) + ExtraFee;

            public override decimal CalculateInsurance() => EstimatedCost * 0.08m;

            public override string GetTrackingStatus() => $"Shipment {TrackingCode} is {_trackingStatus}";

            public override void PrintShipment()
            {
                Console.WriteLine("Express Shipment");
                Console.WriteLine($"Tracking Code : {TrackingCode}");
                Console.WriteLine($"Extra Fee     : {ExtraFee:0.##} EGP");
                Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
                Console.WriteLine("--------------------------------------------------");
            }
        }

        // 3. InternationalShipment
        public class InternationalShipment : Shipment
        {
            private decimal _customsFee;
            private readonly string _trackingStatus;

            public InternationalShipment(
                string trackingCode,
                string description,
                decimal weight,
                decimal deliveryFee,
                DeliveryAddress destination,
                decimal customsFee,
                string trackingStatus = "has been Delivered.")
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                CustomsFee = customsFee;
                _trackingStatus = trackingStatus;
            }

            public decimal CustomsFee
            {
                get => _customsFee;
                set
                {
                    if (value < 0m)
                        throw new ArgumentOutOfRangeException(nameof(CustomsFee), "CustomsFee cannot be negative.");
                    _customsFee = value;
                }
            }

            public override decimal EstimatedCost => DeliveryFee + (Weight * 20m) + CustomsFee;

            public override decimal CalculateInsurance() => EstimatedCost * 0.12m;

            public override string GetTrackingStatus() =>
                _trackingStatus.StartsWith("has ", StringComparison.OrdinalIgnoreCase)
                    ? $"Shipment {TrackingCode} {_trackingStatus}"
                    : $"Shipment {TrackingCode} is {_trackingStatus}";

            public override void PrintShipment()
            {
                Console.WriteLine("International Shipment");
                Console.WriteLine($"Tracking Code       : {TrackingCode}");
                Console.WriteLine($"Destination Country : {Destination.Country}");
                Console.WriteLine($"Estimated Cost      : {EstimatedCost:0.##} EGP");
                Console.WriteLine("--------------------------------------------------");
            }
        }

        // 6. DeliveryReport
        public static class DeliveryReport
        {
            public static void PrintShipment(ITrackable shipment)
            {
                if (shipment is null) throw new ArgumentNullException(nameof(shipment));
                Console.WriteLine(shipment.GetTrackingStatus());
            }

            public static void PrintInsurance(IInsurable shipment)
            {
                if (shipment is null) throw new ArgumentNullException(nameof(shipment));

                string label = shipment switch
                {
                    StandardShipment => "Standard Shipment Insurance",
                    ExpressShipment => "Express Shipment Insurance",
                    InternationalShipment => "International Shipment Insurance",
                    _ => $"{shipment.GetType().Name} Insurance"
                };

                Console.WriteLine($"{label}: {shipment.CalculateInsurance():F2} EGP");
            }
        }

        // 7. DeliveryCenter (reused from Assignment 03 + PrintTrackingStatuses)
        public class DeliveryCenter
        {
            private readonly List<Shipment> _shipments = new();

            public IReadOnlyList<Shipment> Shipments => _shipments;

            public void AddShipment(Shipment shipment)
            {
                if (shipment is null) throw new ArgumentNullException(nameof(shipment));
                _shipments.Add(shipment);
            }

            public void PrintAllShipments()
            {
                Console.WriteLine("==================================================");
                Console.WriteLine("Delivery Center");
                Console.WriteLine("==================================================");
                Console.WriteLine();

                foreach (Shipment shipment in _shipments)
                {
                    shipment.PrintShipment();
                }
            }

            public void PrintTrackingStatuses()
            {
                Console.WriteLine("Tracking Status");
                foreach (ITrackable t in _shipments)
                {
                    Console.WriteLine(t.GetTrackingStatus());
                }
            }

            public void PrintAllInsurances()
            {
                Console.WriteLine("Insurance");
                foreach (IInsurable i in _shipments)
                {
                    DeliveryReport.PrintInsurance(i);
                }
            }
        }

        // 8. Main() Checklist
        internal class Program
        {
            private static void Main()
            {
                // a, b, c: Create shipments matching expected costs (95, 100, 260 EGP)
                var standard = new StandardShipment(
                    trackingCode: "SH001",
                    description: "Laptop",
                    weight: 2m,
                    deliveryFee: 75m,
                    destination: new DeliveryAddress("10 Tahrir St", "Cairo", "Egypt"));

                var express = new ExpressShipment(
                    trackingCode: "SH002",
                    description: "Smartphone",
                    weight: 2m,
                    deliveryFee: 50m,
                    destination: new DeliveryAddress("Corniche Rd", "Alexandria", "Egypt"),
                    extraFee: 30m);

                var international = new InternationalShipment(
                    trackingCode: "SH003",
                    description: "Hardware Kit",
                    weight: 3m,
                    deliveryFee: 100m,
                    destination: new DeliveryAddress("Alexanderplatz 1", "Berlin", "Germany"),
                    customsFee: 100m);

                // d: Add all shipments to DeliveryCenter
                var center = new DeliveryCenter();
                center.AddShipment(standard);
                center.AddShipment(express);
                center.AddShipment(international);

                // e: Print all shipment details
                center.PrintAllShipments();

                // f: Print tracking status of every shipment
                center.PrintTrackingStatuses();

                // g: Print insurance cost of every shipment
                center.PrintAllInsurances();

                // h: Store in ITrackable[] and print tracking statuses via polymorphism
                ITrackable[] trackables = { standard, express, international };
                foreach (ITrackable t in trackables)
                {
                    DeliveryReport.PrintShipment(t);
                }

                // i: Store in IInsurable[] and print insurance values via polymorphism
                IInsurable[] insurables = { standard, express, international };
                foreach (IInsurable i in insurables)
                {
                    DeliveryReport.PrintInsurance(i);
                }

                Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
            }
        }
    } using System;
    using System.Collections.Generic;

    namespace SmartDeliveryManagementSystem
    {
        // 4. ITrackable Interface
        public interface ITrackable
        {
            string GetTrackingStatus();
        }

        // 5. IInsurable Interface
        public interface IInsurable
        {
            decimal CalculateInsurance();
        }

        // Existing Assignment 03 Value/Address Type
        public sealed class DeliveryAddress
        {
            public string Street { get; }
            public string City { get; }
            public string Country { get; }

            public DeliveryAddress(string street, string city, string country)
            {
                if (string.IsNullOrWhiteSpace(street))
                    throw new ArgumentException("Street cannot be empty.", nameof(street));
                if (string.IsNullOrWhiteSpace(city))
                    throw new ArgumentException("City cannot be empty.", nameof(city));
                if (string.IsNullOrWhiteSpace(country))
                    throw new ArgumentException("Country cannot be empty.", nameof(country));

                Street = street.Trim();
                City = city.Trim();
                Country = country.Trim();
            }

            public override string ToString() => $"{Street}, {City}, {Country}";
        }

        // 1 & 2. Abstract Shipment Base Class (keeps Assignment 03 validation rules)
        public abstract class Shipment : ITrackable, IInsurable
        {
            private string _trackingCode = string.Empty;
            private string _description = string.Empty;
            private decimal _weight;
            private decimal _deliveryFee;
            private DeliveryAddress _destination = null!;

            protected Shipment(
                string trackingCode,
                string description,
                decimal weight,
                decimal deliveryFee,
                DeliveryAddress destination)
            {
                TrackingCode = trackingCode;
                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
                Destination = destination;
            }

            public string TrackingCode
            {
                get => _trackingCode;
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                        throw new ArgumentException("TrackingCode cannot be null or empty.", nameof(TrackingCode));
                    _trackingCode = value.Trim();
                }
            }

            public string Description
            {
                get => _description;
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                        throw new ArgumentException("Description cannot be null or empty.", nameof(Description));
                    _description = value.Trim();
                }
            }

            public decimal Weight
            {
                get => _weight;
                set
                {
                    if (value <= 0m)
                        throw new ArgumentOutOfRangeException(nameof(Weight), "Weight must be greater than zero.");
                    _weight = value;
                }
            }

            public decimal DeliveryFee
            {
                get => _deliveryFee;
                set
                {
                    if (value < 0m)
                        throw new ArgumentOutOfRangeException(nameof(DeliveryFee), "DeliveryFee cannot be negative.");
                    _deliveryFee = value;
                }
            }

            public DeliveryAddress Destination
            {
                get => _destination;
                set => _destination = value ?? throw new ArgumentNullException(nameof(Destination));
            }

            // Abstract members
            public abstract decimal EstimatedCost { get; }
            public abstract void PrintShipment();

            // Interface contracts
            public abstract string GetTrackingStatus();
            public abstract decimal CalculateInsurance();
        }

        // 3. StandardShipment
        public class StandardShipment : Shipment
        {
            private readonly string _trackingStatus;

            public StandardShipment(
                string trackingCode,
                string description,
                decimal weight,
                decimal deliveryFee,
                DeliveryAddress destination,
                string trackingStatus = "Ready.")
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                _trackingStatus = trackingStatus;
            }

            public override decimal EstimatedCost => DeliveryFee + (Weight * 10m);

            public override decimal CalculateInsurance() => EstimatedCost * 0.05m;

            public override string GetTrackingStatus() => $"Shipment {TrackingCode} is {_trackingStatus}";

            public override void PrintShipment()
            {
                Console.WriteLine("Standard Shipment");
                Console.WriteLine();
                Console.WriteLine($"Tracking Code : {TrackingCode}");
                Console.WriteLine($"Description   : {Description}");
                Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
                Console.WriteLine();
                Console.WriteLine("--------------------------------------------------");
            }
        }

        // 3. ExpressShipment
        public class ExpressShipment : Shipment
        {
            private decimal _extraFee;
            private readonly string _trackingStatus;

            public ExpressShipment(
                string trackingCode,
                string description,
                decimal weight,
                decimal deliveryFee,
                DeliveryAddress destination,
                decimal extraFee,
                string trackingStatus = "Out for Delivery.")
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                ExtraFee = extraFee;
                _trackingStatus = trackingStatus;
            }

            public decimal ExtraFee
            {
                get => _extraFee;
                set
                {
                    if (value < 0m)
                        throw new ArgumentOutOfRangeException(nameof(ExtraFee), "ExtraFee cannot be negative.");
                    _extraFee = value;
                }
            }

            public override decimal EstimatedCost => DeliveryFee + (Weight * 10m) + ExtraFee;

            public override decimal CalculateInsurance() => EstimatedCost * 0.08m;

            public override string GetTrackingStatus() => $"Shipment {TrackingCode} is {_trackingStatus}";

            public override void PrintShipment()
            {
                Console.WriteLine("Express Shipment");
                Console.WriteLine($"Tracking Code : {TrackingCode}");
                Console.WriteLine($"Extra Fee     : {ExtraFee:0.##} EGP");
                Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
                Console.WriteLine("--------------------------------------------------");
            }
        }

        // 3. InternationalShipment
        public class InternationalShipment : Shipment
        {
            private decimal _customsFee;
            private readonly string _trackingStatus;

            public InternationalShipment(
                string trackingCode,
                string description,
                decimal weight,
                decimal deliveryFee,
                DeliveryAddress destination,
                decimal customsFee,
                string trackingStatus = "has been Delivered.")
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                CustomsFee = customsFee;
                _trackingStatus = trackingStatus;
            }

            public decimal CustomsFee
            {
                get => _customsFee;
                set
                {
                    if (value < 0m)
                        throw new ArgumentOutOfRangeException(nameof(CustomsFee), "CustomsFee cannot be negative.");
                    _customsFee = value;
                }
            }

            public override decimal EstimatedCost => DeliveryFee + (Weight * 20m) + CustomsFee;

            public override decimal CalculateInsurance() => EstimatedCost * 0.12m;

            public override string GetTrackingStatus() =>
                _trackingStatus.StartsWith("has ", StringComparison.OrdinalIgnoreCase)
                    ? $"Shipment {TrackingCode} {_trackingStatus}"
                    : $"Shipment {TrackingCode} is {_trackingStatus}";

            public override void PrintShipment()
            {
                Console.WriteLine("International Shipment");
                Console.WriteLine($"Tracking Code       : {TrackingCode}");
                Console.WriteLine($"Destination Country : {Destination.Country}");
                Console.WriteLine($"Estimated Cost      : {EstimatedCost:0.##} EGP");
                Console.WriteLine("--------------------------------------------------");
            }
        }

        // 6. DeliveryReport
        public static class DeliveryReport
        {
            public static void PrintShipment(ITrackable shipment)
            {
                if (shipment is null) throw new ArgumentNullException(nameof(shipment));
                Console.WriteLine(shipment.GetTrackingStatus());
            }

            public static void PrintInsurance(IInsurable shipment)
            {
                if (shipment is null) throw new ArgumentNullException(nameof(shipment));

                string label = shipment switch
                {
                    StandardShipment => "Standard Shipment Insurance",
                    ExpressShipment => "Express Shipment Insurance",
                    InternationalShipment => "International Shipment Insurance",
                    _ => $"{shipment.GetType().Name} Insurance"
                };

                Console.WriteLine($"{label}: {shipment.CalculateInsurance():F2} EGP");
            }
        }

        // 7. DeliveryCenter (reused from Assignment 03 + PrintTrackingStatuses)
        public class DeliveryCenter
        {
            private readonly List<Shipment> _shipments = new();

            public IReadOnlyList<Shipment> Shipments => _shipments;

            public void AddShipment(Shipment shipment)
            {
                if (shipment is null) throw new ArgumentNullException(nameof(shipment));
                _shipments.Add(shipment);
            }

            public void PrintAllShipments()
            {
                Console.WriteLine("==================================================");
                Console.WriteLine("Delivery Center");
                Console.WriteLine("==================================================");
                Console.WriteLine();

                foreach (Shipment shipment in _shipments)
                {
                    shipment.PrintShipment();
                }
            }

            public void PrintTrackingStatuses()
            {
                Console.WriteLine("Tracking Status");
                foreach (ITrackable t in _shipments)
                {
                    Console.WriteLine(t.GetTrackingStatus());
                }
            }

            public void PrintAllInsurances()
            {
                Console.WriteLine("Insurance");
                foreach (IInsurable i in _shipments)
                {
                    DeliveryReport.PrintInsurance(i);
                }
            }
        }

        // 8. Main() Checklist
        internal class Program
        {
            private static void Main()
            {
                // a, b, c: Create shipments matching expected costs (95, 100, 260 EGP)
                var standard = new StandardShipment(
                    trackingCode: "SH001",
                    description: "Laptop",
                    weight: 2m,
                    deliveryFee: 75m,
                    destination: new DeliveryAddress("10 Tahrir St", "Cairo", "Egypt"));

                var express = new ExpressShipment(
                    trackingCode: "SH002",
                    description: "Smartphone",
                    weight: 2m,
                    deliveryFee: 50m,
                    destination: new DeliveryAddress("Corniche Rd", "Alexandria", "Egypt"),
                    extraFee: 30m);

                var international = new InternationalShipment(
                    trackingCode: "SH003",
                    description: "Hardware Kit",
                    weight: 3m,
                    deliveryFee: 100m,
                    destination: new DeliveryAddress("Alexanderplatz 1", "Berlin", "Germany"),
                    customsFee: 100m);

                // d: Add all shipments to DeliveryCenter
                var center = new DeliveryCenter();
                center.AddShipment(standard);
                center.AddShipment(express);
                center.AddShipment(international);

                // e: Print all shipment details
                center.PrintAllShipments();

                // f: Print tracking status of every shipment
                center.PrintTrackingStatuses();

                // g: Print insurance cost of every shipment
                center.PrintAllInsurances();

                // h: Store in ITrackable[] and print tracking statuses via polymorphism
                ITrackable[] trackables = { standard, express, international };
                foreach (ITrackable t in trackables)
                {
                    DeliveryReport.PrintShipment(t);
                }

                // i: Store in IInsurable[] and print insurance values via polymorphism
                IInsurable[] insurables = { standard, express, international };
                foreach (IInsurable i in insurables)
                {
                    DeliveryReport.PrintInsurance(i);
                }

                Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
            }
        }
    }
}
