using ParkingLot.BusinessLogic.Calculators;
using ParkingLot.BusinessLogic.Interfaces;
using ParkingLot.BusinessLogic.Services;
using ParkingLot.BusinessLogic.Validators;
using ParkingLot.DataAccess;
using ParkingLot.DataAccess.Repositories;
using ParkingLot.Infrastructure;

namespace ParkingLot;

/// <summary>Корень композиции: создает базу данных, репозитории и сервисы и связывает их между собой.</summary>
public sealed class ApplicationServices : IDisposable
{
    private readonly DatabaseContext database;

    private ApplicationServices(DatabaseContext database)
    {
        this.database = database;
        PlateValidator = new PlateNumberValidator();
        OwnerChecker = new OwnerValidator();
    }

    /// <summary>Проверка госномеров.</summary>
    public PlateNumberValidator PlateValidator { get; }

    /// <summary>Проверка данных владельцев.</summary>
    public OwnerValidator OwnerChecker { get; }

    /// <summary>Вход в систему.</summary>
    public AuthService Auth { get; private set; } = null!;

    /// <summary>Регистрация въезда и выезда.</summary>
    public ParkingService Parking { get; private set; } = null!;

    /// <summary>Прием оплаты.</summary>
    public PaymentService Payments { get; private set; } = null!;

    /// <summary>Задолженности.</summary>
    public DebtService Debts { get; private set; } = null!;

    /// <summary>Отчеты.</summary>
    public ReportService Reports { get; private set; } = null!;

    /// <summary>Клиентская база.</summary>
    public OwnerService Owners { get; private set; } = null!;

    /// <summary>Создает все сервисы приложения.</summary>
    /// <param name="connectionString">Строка подключения к базе данных.</param>
    /// <param name="receiptsFolder">Папка для файлов чеков.</param>
    /// <returns>Готовый набор сервисов.</returns>
    public static ApplicationServices Create(string connectionString, string receiptsFolder)
    {
        DatabaseContext database = new DatabaseContext(connectionString);
        DatabaseInitializer.Initialize(database);
        ApplicationServices services = new ApplicationServices(database);
        services.Build(receiptsFolder);
        return services;
    }

    /// <summary>Закрывает подключение к базе данных.</summary>
    public void Dispose()
    {
        database.Dispose();
    }

    private void Build(string receiptsFolder)
    {
        IVehicleRepository vehicles = new VehicleRepository(database);
        IOwnerRepository owners = new OwnerRepository(database);
        IPlaceRepository places = new PlaceRepository(database);
        ISessionRepository sessions = new SessionRepository(database);
        ITariffRepository tariffs = new TariffRepository(database);
        IDiscountRepository discounts = new DiscountRepository(database);
        IPaymentRepository payments = new PaymentRepository(database);
        IDebtorRepository debtors = new DebtorRepository(database);
        IUserRepository users = new UserRepository(database);

        Debts = new DebtService(database, debtors, sessions, places, payments, vehicles);
        BillingService billing = new BillingService(
            new TariffCalculator(), new DiscountCalculator(), Debts, tariffs, owners, discounts, payments, sessions);
        Parking = new ParkingService(
            sessions, vehicles, owners, places, tariffs, PlateValidator, new PlateScannerStub(), billing, database);
        Payments = new PaymentService(
            new BankGatewayStub(),
            new ReceiptPrinterStub(receiptsFolder),
            new BarrierControllerStub(),
            Debts,
            Parking,
            payments,
            sessions,
            database);
        Reports = new ReportService(sessions, payments, debtors);
        Owners = new OwnerService(owners, vehicles, tariffs, OwnerChecker, PlateValidator, database);
        Auth = new AuthService(users);
    }
}
