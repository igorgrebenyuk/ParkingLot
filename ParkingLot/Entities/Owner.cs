namespace ParkingLot.Entities;

/// <summary>Владелец транспортного средства (клиент).</summary>
public class Owner : IEntity
{
    /// <inheritdoc />
    public int Id { get; set; }

    /// <summary>ФИО владельца.</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>Номер мобильного телефона.</summary>
    public string Phone { get; set; } = string.Empty;

    /// <summary>Статус клиента.</summary>
    public ClientStatus Status { get; set; } = ClientStatus.OneTime;

    /// <summary>Льготная категория.</summary>
    public BenefitCategory BenefitCategory { get; set; } = BenefitCategory.None;

    /// <summary>Номер дисконтной карты или договора.</summary>
    public string DiscountCardNumber { get; set; } = string.Empty;

    /// <summary>Индивидуальный тариф; null, если применяется тариф по умолчанию.</summary>
    public int? TariffId { get; set; }

    /// <summary>Проверяет, что клиент постоянный.</summary>
    /// <returns>true для постоянного клиента.</returns>
    public bool IsRegular()
    {
        return Status == ClientStatus.Regular;
    }
}
