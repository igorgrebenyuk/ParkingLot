using ParkingLot.BusinessLogic.Interfaces;
using ParkingLot.BusinessLogic.Models;
using ParkingLot.BusinessLogic.Validators;
using ParkingLot.DataAccess;
using ParkingLot.Entities;

namespace ParkingLot.BusinessLogic.Services;

/// <summary>Регистрация въезда и выезда автомобилей.</summary>
public class ParkingService
{
    private readonly ISessionRepository sessionRepository;
    private readonly IVehicleRepository vehicleRepository;
    private readonly IOwnerRepository ownerRepository;
    private readonly IPlaceRepository placeRepository;
    private readonly ITariffRepository tariffRepository;
    private readonly PlateNumberValidator plateValidator;
    private readonly IPlateScanner scanner;
    private readonly BillingService billingService;
    private readonly DatabaseContext database;

    /// <summary>Создает сервис.</summary>
    /// <param name="sessionRepository">Репозиторий сессий.</param>
    /// <param name="vehicleRepository">Репозиторий автомобилей.</param>
    /// <param name="ownerRepository">Репозиторий владельцев.</param>
    /// <param name="placeRepository">Репозиторий мест.</param>
    /// <param name="tariffRepository">Репозиторий тарифов.</param>
    /// <param name="plateValidator">Проверка госномеров.</param>
    /// <param name="scanner">Сканер госномеров.</param>
    /// <param name="billingService">Сервис расчета.</param>
    /// <param name="database">Контекст базы данных.</param>
    public ParkingService(
        ISessionRepository sessionRepository,
        IVehicleRepository vehicleRepository,
        IOwnerRepository ownerRepository,
        IPlaceRepository placeRepository,
        ITariffRepository tariffRepository,
        PlateNumberValidator plateValidator,
        IPlateScanner scanner,
        BillingService billingService,
        DatabaseContext database)
    {
        this.sessionRepository = sessionRepository;
        this.vehicleRepository = vehicleRepository;
        this.ownerRepository = ownerRepository;
        this.placeRepository = placeRepository;
        this.tariffRepository = tariffRepository;
        this.plateValidator = plateValidator;
        this.scanner = scanner;
        this.billingService = billingService;
        this.database = database;
    }

    /// <summary>Регистрирует въезд: находит или создает автомобиль, определяет тариф, выдает место.</summary>
    /// <param name="plate">Введенный госномер.</param>
    /// <param name="model">Марка и модель (обязательна для нового автомобиля).</param>
    /// <param name="color">Цвет автомобиля.</param>
    /// <param name="operatorId">Идентификатор оператора.</param>
    /// <returns>Сессия, госномер и номер места.</returns>
    public EntryResult RegisterEntry(string plate, string model, string color, int operatorId)
    {
        string normalized = plateValidator.Normalize(plate);
        if (!plateValidator.IsValid(normalized))
        {
            throw new BusinessException(
                "Госномер введен неверно. Используйте формат Х000ХХ000, например А123ВС77: "
                + "русские буквы А, В, Е, К, М, Н, О, Р, С, Т, У, Х, три цифры и код региона из 2–3 цифр.");
        }

        return database.RunInTransaction(() => CreateSession(normalized, model.Trim(), color.Trim(), operatorId));
    }

    /// <summary>Регистрирует выезд: фиксирует время, рассчитывает стоимость и переводит сессию в ожидание оплаты.</summary>
    /// <param name="plateOrPlace">Госномер или номер парковочного места.</param>
    /// <returns>Сессия, платеж и госномер.</returns>
    public ExitResult RegisterExit(string plateOrPlace)
    {
        string text = (plateOrPlace ?? string.Empty).Trim();
        if (text.Length == 0)
        {
            throw new BusinessException("Введите госномер или номер парковочного места, чтобы зарегистрировать выезд.");
        }

        return database.RunInTransaction(() => CalculateExit(text));
    }

    /// <summary>Находит незавершенную сессию автомобиля.</summary>
    /// <param name="plate">Введенный госномер.</param>
    /// <returns>Сессия или null.</returns>
    public ParkingSession? FindActiveSession(string plate)
    {
        return sessionRepository.FindActiveByPlate(plateValidator.Normalize(plate));
    }

    /// <summary>Завершает сессию после оплаты и освобождает место.</summary>
    /// <param name="sessionId">Идентификатор сессии.</param>
    public void CloseSession(int sessionId)
    {
        database.RunInTransaction(() =>
        {
            ParkingSession session = sessionRepository.GetById(sessionId)
                ?? throw new BusinessException("Сессия не найдена.");
            session.Status = SessionStatus.Completed;
            sessionRepository.Update(session);
            SetPlaceState(session.PlaceId, PlaceState.Free);
        });
    }

    /// <summary>Запрашивает номер у сканера и приводит его к единому виду.</summary>
    /// <returns>Распознанный номер или пустая строка.</returns>
    public string ScanPlate()
    {
        return plateValidator.Normalize(scanner.Scan());
    }

    /// <summary>Возвращает карту парковочных мест с номерами стоящих автомобилей.</summary>
    /// <returns>Список мест.</returns>
    public List<PlaceInfo> GetPlaceMap()
    {
        Dictionary<int, string> platesByPlace = new Dictionary<int, string>();
        foreach (ParkingSession session in sessionRepository.GetOnLot())
        {
            Vehicle? vehicle = vehicleRepository.GetById(session.VehicleId);
            platesByPlace[session.PlaceId] = vehicle?.LicensePlate ?? string.Empty;
        }

        return placeRepository.GetAll()
            .Select(place => new PlaceInfo
            {
                Place = place,
                LicensePlate = platesByPlace.GetValueOrDefault(place.Id, string.Empty)
            })
            .ToList();
    }

    private EntryResult CreateSession(string plate, string model, string color, int operatorId)
    {
        if (sessionRepository.FindActiveByPlate(plate) != null)
        {
            throw new BusinessException($"Автомобиль {plate} уже находится на стоянке. Зарегистрируйте его выезд.");
        }

        Vehicle vehicle = vehicleRepository.FindByPlate(plate) ?? CreateVehicle(plate, model, color);
        Owner? owner = vehicle.OwnerId.HasValue ? ownerRepository.GetById(vehicle.OwnerId.Value) : null;
        ParkingPlace place = AssignFreePlace();
        Tariff tariff = ResolveTariff(owner);

        ParkingSession session = new ParkingSession
        {
            VehicleId = vehicle.Id,
            PlaceId = place.Id,
            TariffId = tariff.Id,
            OperatorId = operatorId,
            EntryTime = DateTime.Now,
            Status = SessionStatus.Active
        };
        sessionRepository.Add(session);

        place.State = PlaceState.Occupied;
        placeRepository.Update(place);
        return new EntryResult { Session = session, LicensePlate = plate, PlaceNumber = place.Number };
    }

    private Vehicle CreateVehicle(string plate, string model, string color)
    {
        if (model.Length == 0)
        {
            throw new BusinessException("Автомобиль впервые на стоянке. Укажите марку и модель, затем повторите регистрацию въезда.");
        }

        Vehicle vehicle = new Vehicle { LicensePlate = plate, BrandModel = model, Color = color };
        vehicleRepository.Add(vehicle);
        return vehicle;
    }

    private ExitResult CalculateExit(string text)
    {
        ParkingSession session = FindSessionByPlateOrPlace(text)
            ?? throw new BusinessException(
                "Активная сессия не найдена. Проверьте госномер или номер места: возможно, автомобиль уже выехал.");
        Vehicle vehicle = vehicleRepository.GetById(session.VehicleId)
            ?? throw new BusinessException("Автомобиль сессии не найден в базе данных.");

        if (session.Status == SessionStatus.Debtor)
        {
            throw new BusinessException(
                $"Выезд автомобиля {vehicle.LicensePlate} заблокирован: у него есть задолженность. "
                + "Обратитесь к управляющему для снятия блокировки после погашения долга.");
        }

        session.ExitTime = DateTime.Now;
        session.Status = SessionStatus.Calculation;
        sessionRepository.Update(session);
        Payment payment = billingService.CalculateBill(session);
        return new ExitResult { Session = session, Payment = payment, LicensePlate = vehicle.LicensePlate };
    }

    private ParkingSession? FindSessionByPlateOrPlace(string text)
    {
        ParkingSession? byPlate = sessionRepository.FindActiveByPlate(plateValidator.Normalize(text));
        if (byPlate != null)
        {
            return byPlate;
        }

        ParkingPlace? place = placeRepository.GetByNumber(text);
        if (place == null)
        {
            return null;
        }

        return sessionRepository.FindActiveByPlaceId(place.Id);
    }

    private ParkingPlace AssignFreePlace()
    {
        return placeRepository.GetFreePlace()
            ?? throw new BusinessException("Свободных парковочных мест нет. Дождитесь выезда автомобиля.");
    }

    private Tariff ResolveTariff(Owner? owner)
    {
        if (owner != null && owner.TariffId.HasValue)
        {
            Tariff? individual = tariffRepository.GetById(owner.TariffId.Value);
            if (individual != null)
            {
                return individual;
            }
        }

        return tariffRepository.GetDefault()
            ?? throw new BusinessException("Тариф по умолчанию не задан в базе данных. Обратитесь к администратору.");
    }

    private void SetPlaceState(int placeId, PlaceState state)
    {
        ParkingPlace? place = placeRepository.GetById(placeId);
        if (place == null)
        {
            return;
        }

        place.State = state;
        placeRepository.Update(place);
    }
}
