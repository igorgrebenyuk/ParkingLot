using ParkingLot.BusinessLogic;
using ParkingLot.BusinessLogic.Models;
using ParkingLot.Entities;
using Xunit;

namespace ParkingLot.Tests;

/// <summary>Сквозные тесты: въезд, выезд, оплата и блокировка должника на базе в памяти.</summary>
public class ParkingFlowTests : IDisposable
{
    private const string Plate = "А123ВС77";
    private const int OperatorId = 1;

    private readonly string receiptsFolder = Path.Combine(Path.GetTempPath(), "ParkingLotTests_" + Guid.NewGuid().ToString("N"));
    private readonly ApplicationServices services;

    /// <summary>Создает сервисы с пустой базой в памяти.</summary>
    public ParkingFlowTests()
    {
        services = ApplicationServices.Create("Data Source=:memory:", receiptsFolder);
    }

    /// <summary>Освобождает ресурсы.</summary>
    public void Dispose()
    {
        services.Dispose();
        if (Directory.Exists(receiptsFolder))
        {
            Directory.Delete(receiptsFolder, true);
        }
    }

    /// <summary>Успешная оплата картой освобождает место.</summary>
    [Fact]
    public void CardPayment_Success_FreesPlace()
    {
        services.Parking.RegisterEntry(Plate, "Lada Vesta", "белый", OperatorId);
        ExitResult exit = services.Parking.RegisterExit(Plate);

        PaymentResult result = services.Payments.ProcessCardPayment(exit.Payment, "4111111111111111");

        Assert.True(result.IsSuccess);
        Assert.DoesNotContain(services.Parking.GetPlaceMap(), info => info.Place.State != PlaceState.Free);
        Assert.Empty(services.Debts.GetDebtors());
    }

    /// <summary>Отказ банка делает автомобиль должником, повторный выезд запрещен.</summary>
    [Fact]
    public void CardPayment_Declined_BlocksExit()
    {
        services.Parking.RegisterEntry(Plate, "Lada Vesta", "белый", OperatorId);
        ExitResult exit = services.Parking.RegisterExit(Plate);

        PaymentResult result = services.Payments.ProcessCardPayment(exit.Payment, "4111111111110000");

        Assert.False(result.IsSuccess);
        Assert.Single(services.Debts.GetDebtors());
        Assert.Throws<BusinessException>(() => services.Parking.RegisterExit(Plate));
    }

    /// <summary>Недостаточная сумма наличными создает долг на остаток.</summary>
    [Fact]
    public void CashPayment_Partial_CreatesDebt()
    {
        services.Parking.RegisterEntry(Plate, "Lada Vesta", "белый", OperatorId);
        ExitResult exit = services.Parking.RegisterExit(Plate);

        services.Payments.AcceptCashPayment(exit.Payment, 40m);

        DebtorInfo debtor = Assert.Single(services.Debts.GetDebtors());
        Assert.Equal(60m, debtor.DebtAmount);
    }

    /// <summary>Снятие блокировки освобождает место и убирает запись из списка должников.</summary>
    [Fact]
    public void ReleaseDebtor_FreesPlace()
    {
        services.Parking.RegisterEntry(Plate, "Lada Vesta", "белый", OperatorId);
        ExitResult exit = services.Parking.RegisterExit(Plate);
        services.Payments.AcceptCashPayment(exit.Payment, 10m);
        DebtorInfo debtor = Assert.Single(services.Debts.GetDebtors());

        services.Debts.ReleaseDebtor(debtor.RecordId);

        Assert.Empty(services.Debts.GetDebtors());
        Assert.DoesNotContain(services.Parking.GetPlaceMap(), info => info.Place.State != PlaceState.Free);
    }

    /// <summary>Повторный въезд того же автомобиля, пока он на стоянке, запрещен.</summary>
    [Fact]
    public void Entry_TwiceWithoutExit_IsRejected()
    {
        services.Parking.RegisterEntry(Plate, "Lada Vesta", "белый", OperatorId);

        Assert.Throws<BusinessException>(() => services.Parking.RegisterEntry(Plate, "Lada Vesta", "белый", OperatorId));
    }
}
