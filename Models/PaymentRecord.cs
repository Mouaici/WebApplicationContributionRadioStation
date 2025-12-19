using System;

public class PaymentRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public DateTime Month { get; set; }

    public decimal HoursWorked { get; set; }
    public int EventCount { get; set; }

    public decimal BaseAmount { get; set; }
    public decimal Vat { get; set; }
    public decimal TotalAmount { get; set; }
}