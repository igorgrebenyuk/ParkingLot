using ParkingLot.BusinessLogic.Validators;
using ParkingLot.Entities;
using Xunit;

namespace ParkingLot.Tests;

/// <summary>Тесты проверки госномеров и данных владельцев.</summary>
public class ValidatorTests
{
    private readonly PlateNumberValidator plates = new PlateNumberValidator();
    private readonly OwnerValidator owners = new OwnerValidator();

    /// <summary>Корректные номера принимаются.</summary>
    [Theory]
    [InlineData("А123ВС77")]
    [InlineData("К001ОР199")]
    public void Plate_Valid(string plate)
    {
        Assert.True(plates.IsValid(plate));
    }

    /// <summary>Некорректные номера отклоняются.</summary>
    [Theory]
    [InlineData("")]
    [InlineData("А12ВС77")]
    [InlineData("Ж123ВС77")]
    [InlineData("A123BC77")]
    [InlineData("А123ВС7")]
    public void Plate_Invalid(string plate)
    {
        Assert.False(plates.IsValid(plate));
    }

    /// <summary>Латинские буквы-двойники заменяются русскими, пробелы убираются.</summary>
    [Fact]
    public void Plate_Normalize_ReplacesLatinLookalikes()
    {
        string normalized = plates.Normalize(" a123 bc77 ");

        Assert.Equal("А123ВС77", normalized);
        Assert.True(plates.IsValid(normalized));
    }

    /// <summary>У постоянного клиента ФИО обязательно.</summary>
    [Fact]
    public void Owner_RegularWithoutName_IsInvalid()
    {
        Owner owner = new Owner { Status = ClientStatus.Regular, FullName = "  " };

        Assert.False(owners.Validate(owner, out string error));
        Assert.NotEmpty(error);
    }

    /// <summary>Разовый клиент может быть без ФИО, телефон проверяется по формату.</summary>
    [Fact]
    public void Owner_OneTimeWithoutName_IsValid_AndBadPhoneIsNot()
    {
        Owner owner = new Owner { Status = ClientStatus.OneTime };
        Assert.True(owners.Validate(owner, out _));

        owner.Phone = "12ab";
        Assert.False(owners.Validate(owner, out _));
    }
}
