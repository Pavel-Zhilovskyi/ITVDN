namespace itvdnLes3;

internal class Invoice
{
    DateTime date;

    public DateTime Date {  get; init; }

    public string Number { init; get; } = null;
    public string To { init; get; } = null;
    public string From { init; get; } = null;

    public decimal Total {  get; private set; }
    public string storeKeeperSurname { get; init; } = null;
    public string forwarderSurname { get; init; } = null;
}
