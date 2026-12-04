using ParkingLot.DataAccess.Repositories;
using ParkingLot.Entities;

namespace ParkingLot.DataAccess;

/// <summary>Создание таблиц базы данных и начальных данных.</summary>
public static class DatabaseInitializer
{
    private const string SchemaSql = """
        CREATE TABLE IF NOT EXISTS Tariffs (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT NOT NULL,
            PricePerHour TEXT NOT NULL,
            PricePerDay TEXT NOT NULL,
            DayThresholdHours INTEGER NOT NULL DEFAULT 24,
            IsDefault INTEGER NOT NULL DEFAULT 0
        );
        CREATE TABLE IF NOT EXISTS Owners (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            FullName TEXT NOT NULL,
            Phone TEXT NOT NULL,
            Status INTEGER NOT NULL,
            BenefitCategory INTEGER NOT NULL,
            DiscountCardNumber TEXT NOT NULL,
            TariffId INTEGER NULL REFERENCES Tariffs(Id) ON DELETE SET NULL
        );
        CREATE TABLE IF NOT EXISTS Vehicles (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            LicensePlate TEXT NOT NULL UNIQUE,
            BrandModel TEXT NOT NULL,
            Color TEXT NOT NULL,
            OwnerId INTEGER NULL REFERENCES Owners(Id) ON DELETE SET NULL
        );
        CREATE TABLE IF NOT EXISTS ParkingPlaces (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Number TEXT NOT NULL UNIQUE,
            Zone TEXT NOT NULL,
            State INTEGER NOT NULL
        );
        CREATE TABLE IF NOT EXISTS Discounts (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT NOT NULL,
            Kind INTEGER NOT NULL,
            Percent TEXT NOT NULL,
            FixedAmount TEXT NOT NULL,
            MinDays INTEGER NOT NULL,
            Category INTEGER NOT NULL
        );
        CREATE TABLE IF NOT EXISTS Users (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Login TEXT NOT NULL UNIQUE,
            PasswordHash TEXT NOT NULL,
            FullName TEXT NOT NULL,
            Role TEXT NOT NULL CHECK (Role IN ('Operator', 'Manager'))
        );
        CREATE TABLE IF NOT EXISTS ParkingSessions (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            VehicleId INTEGER NOT NULL REFERENCES Vehicles(Id),
            PlaceId INTEGER NOT NULL REFERENCES ParkingPlaces(Id),
            TariffId INTEGER NOT NULL REFERENCES Tariffs(Id),
            OperatorId INTEGER NOT NULL REFERENCES Users(Id),
            EntryTime TEXT NOT NULL,
            ExitTime TEXT NULL,
            Status INTEGER NOT NULL
        );
        CREATE TABLE IF NOT EXISTS Payments (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            SessionId INTEGER NOT NULL UNIQUE REFERENCES ParkingSessions(Id),
            BaseCost TEXT NOT NULL,
            AccruedCost TEXT NOT NULL,
            DiscountAmount TEXT NOT NULL,
            Prepayment TEXT NOT NULL,
            Debt TEXT NOT NULL,
            Status INTEGER NOT NULL,
            PaidAt TEXT NULL
        );
        CREATE TABLE IF NOT EXISTS PaymentDiscounts (
            PaymentId INTEGER NOT NULL REFERENCES Payments(Id) ON DELETE CASCADE,
            DiscountId INTEGER NOT NULL REFERENCES Discounts(Id),
            PRIMARY KEY (PaymentId, DiscountId)
        );
        CREATE TABLE IF NOT EXISTS DebtorRecords (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            SessionId INTEGER NOT NULL REFERENCES ParkingSessions(Id),
            DebtAmount TEXT NOT NULL,
            AddedAt TEXT NOT NULL,
            ReleasedAt TEXT NULL
        );
        CREATE INDEX IF NOT EXISTS IdxSessionsStatus ON ParkingSessions(Status);
        """;

    /// <summary>Создает таблицы и, если база пуста, заполняет ее начальными данными.</summary>
    /// <param name="context">Контекст базы данных.</param>
    public static void Initialize(DatabaseContext context)
    {
        context.RunInTransaction(() =>
        {
            context.ExecuteNonQuery(SchemaSql);
            SeedIfEmpty(context);
        });
    }

    private static void SeedIfEmpty(DatabaseContext context)
    {
        TariffRepository tariffs = new TariffRepository(context);
        if (tariffs.GetAll().Count > 0)
        {
            return;
        }

        SeedTariffs(tariffs);
        SeedDiscounts(new DiscountRepository(context));
        SeedUsers(new UserRepository(context));
        SeedPlaces(new PlaceRepository(context));
    }

    private static void SeedTariffs(TariffRepository tariffs)
    {
        tariffs.Add(new Tariff
        {
            Name = "Базовый",
            PricePerHour = 100m,
            PricePerDay = 800m,
            DayThresholdHours = 24,
            IsDefault = true
        });
        tariffs.Add(new Tariff
        {
            Name = "Постоянный клиент",
            PricePerHour = 80m,
            PricePerDay = 600m,
            DayThresholdHours = 24,
            IsDefault = false
        });
    }

    private static void SeedDiscounts(DiscountRepository discounts)
    {
        discounts.Add(new Discount
        {
            Name = "Пенсионер", Kind = DiscountKind.ByClientType, Percent = 20m, Category = BenefitCategory.Pensioner
        });
        discounts.Add(new Discount
        {
            Name = "Инвалид", Kind = DiscountKind.ByClientType, Percent = 20m, Category = BenefitCategory.Disabled
        });
        discounts.Add(new Discount
        {
            Name = "Длительная стоянка от 5 суток", Kind = DiscountKind.ByDuration, Percent = 10m, MinDays = 5
        });
        discounts.Add(new Discount
        {
            Name = "Дисконтная карта", Kind = DiscountKind.DiscountCard, Percent = 5m
        });
    }

    private static void SeedUsers(UserRepository users)
    {
        users.Add(new Operator
        {
            Login = "operator", PasswordHash = PasswordHasher.Hash("operator123"), FullName = "Оператор смены"
        });
        users.Add(new Manager
        {
            Login = "manager", PasswordHash = PasswordHasher.Hash("manager123"), FullName = "Управляющий"
        });
    }

    private static void SeedPlaces(PlaceRepository places)
    {
        foreach (string zone in new[] { "A", "B" })
        {
            for (int number = 1; number <= 12; number++)
            {
                places.Add(new ParkingPlace { Number = $"{zone}-{number:00}", Zone = zone, State = PlaceState.Free });
            }
        }
    }
}
