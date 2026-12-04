using ParkingLot.BusinessLogic.Models;
using ParkingLot.BusinessLogic.Validators;
using ParkingLot.DataAccess;
using ParkingLot.Entities;

namespace ParkingLot.BusinessLogic.Services;

/// <summary>Ведение клиентской базы: владельцы и их автомобили.</summary>
public class OwnerService
{
    private const int MaxBrandModelLength = 50;
    private const int MaxColorLength = 30;

    private readonly IOwnerRepository ownerRepository;
    private readonly IVehicleRepository vehicleRepository;
    private readonly ITariffRepository tariffRepository;
    private readonly OwnerValidator ownerValidator;
    private readonly PlateNumberValidator plateValidator;
    private readonly DatabaseContext database;

    /// <summary>Создает сервис.</summary>
    /// <param name="ownerRepository">Репозиторий владельцев.</param>
    /// <param name="vehicleRepository">Репозиторий автомобилей.</param>
    /// <param name="tariffRepository">Репозиторий тарифов.</param>
    /// <param name="ownerValidator">Проверка данных владельца.</param>
    /// <param name="plateValidator">Проверка госномеров.</param>
    /// <param name="database">Контекст базы данных.</param>
    public OwnerService(
        IOwnerRepository ownerRepository,
        IVehicleRepository vehicleRepository,
        ITariffRepository tariffRepository,
        OwnerValidator ownerValidator,
        PlateNumberValidator plateValidator,
        DatabaseContext database)
    {
        this.ownerRepository = ownerRepository;
        this.vehicleRepository = vehicleRepository;
        this.tariffRepository = tariffRepository;
        this.ownerValidator = ownerValidator;
        this.plateValidator = plateValidator;
        this.database = database;
    }

    /// <summary>Возвращает всех владельцев с их автомобилями и тарифами.</summary>
    /// <returns>Список владельцев.</returns>
    public List<OwnerInfo> GetOwners()
    {
        Dictionary<int, string> tariffNames = tariffRepository.GetAll().ToDictionary(tariff => tariff.Id, tariff => tariff.Name);
        List<OwnerInfo> result = new List<OwnerInfo>();
        foreach (Owner owner in ownerRepository.GetAll())
        {
            string plates = string.Join(", ", vehicleRepository.GetByOwnerId(owner.Id).Select(vehicle => vehicle.LicensePlate));
            string tariffName = owner.TariffId.HasValue ? tariffNames.GetValueOrDefault(owner.TariffId.Value, string.Empty) : string.Empty;
            result.Add(new OwnerInfo { Owner = owner, Plates = plates, TariffName = tariffName });
        }

        return result;
    }

    /// <summary>Возвращает список тарифов для выбора индивидуального тарифа.</summary>
    /// <returns>Список тарифов.</returns>
    public List<Tariff> GetTariffs()
    {
        return tariffRepository.GetAll();
    }

    /// <summary>Находит владельца по госномеру автомобиля.</summary>
    /// <param name="plate">Введенный госномер.</param>
    /// <returns>Владелец или null.</returns>
    public Owner? FindByPlate(string plate)
    {
        Vehicle? vehicle = vehicleRepository.FindByPlate(plateValidator.Normalize(plate));
        if (vehicle == null || !vehicle.OwnerId.HasValue)
        {
            return null;
        }

        return ownerRepository.GetById(vehicle.OwnerId.Value);
    }

    /// <summary>Добавляет владельца и, если указан, его автомобиль.</summary>
    /// <param name="owner">Новый владелец.</param>
    /// <param name="vehicle">Автомобиль владельца или null.</param>
    public void AddOwner(Owner owner, Vehicle? vehicle)
    {
        EnsureOwnerValid(owner);
        database.RunInTransaction(() =>
        {
            ownerRepository.Add(owner);
            if (vehicle != null)
            {
                SaveVehicle(owner.Id, vehicle);
            }
        });
    }

    /// <summary>Сохраняет изменения данных владельца.</summary>
    /// <param name="owner">Измененный владелец.</param>
    public void UpdateOwner(Owner owner)
    {
        EnsureOwnerValid(owner);
        ownerRepository.Update(owner);
    }

    /// <summary>Привязывает автомобиль к существующему владельцу.</summary>
    /// <param name="ownerId">Идентификатор владельца.</param>
    /// <param name="vehicle">Автомобиль.</param>
    public void AttachVehicle(int ownerId, Vehicle vehicle)
    {
        database.RunInTransaction(() => SaveVehicle(ownerId, vehicle));
    }

    /// <summary>Удаляет владельца; его автомобили остаются в базе без владельца.</summary>
    /// <param name="ownerId">Идентификатор владельца.</param>
    public void DeleteOwner(int ownerId)
    {
        ownerRepository.Delete(ownerId);
    }

    private void EnsureOwnerValid(Owner owner)
    {
        owner.FullName = owner.FullName.Trim();
        owner.Phone = owner.Phone.Trim();
        owner.DiscountCardNumber = owner.DiscountCardNumber.Trim();
        if (!ownerValidator.Validate(owner, out string error))
        {
            throw new BusinessException(error);
        }
    }

    private void SaveVehicle(int ownerId, Vehicle vehicle)
    {
        string plate = plateValidator.Normalize(vehicle.LicensePlate);
        if (!plateValidator.IsValid(plate))
        {
            throw new BusinessException("Госномер введен неверно. Используйте формат Х000ХХ000, например А123ВС77.");
        }

        string model = vehicle.BrandModel.Trim();
        string color = vehicle.Color.Trim();
        if (model.Length == 0 || model.Length > MaxBrandModelLength)
        {
            throw new BusinessException($"Укажите марку и модель автомобиля (не более {MaxBrandModelLength} символов).");
        }

        if (color.Length > MaxColorLength)
        {
            throw new BusinessException($"Цвет указан слишком длинно: допускается не более {MaxColorLength} символов.");
        }

        Vehicle? existing = vehicleRepository.FindByPlate(plate);
        if (existing == null)
        {
            vehicleRepository.Add(new Vehicle { LicensePlate = plate, BrandModel = model, Color = color, OwnerId = ownerId });
            return;
        }

        if (existing.OwnerId.HasValue && existing.OwnerId.Value != ownerId)
        {
            throw new BusinessException($"Автомобиль {plate} уже привязан к другому владельцу.");
        }

        existing.OwnerId = ownerId;
        existing.BrandModel = model;
        existing.Color = color;
        vehicleRepository.Update(existing);
    }
}
