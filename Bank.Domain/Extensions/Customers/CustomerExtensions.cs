/*using Bank.Domain.Entities.Customers;


namespace Bank.Domain.Extensions;

public static class CustomerExtensions
{

    // Customer create validations
    public static void ValidateForCreate(this Customer customer, IEnumerable<Customer> existingCustomers)
    {
        var existing = existingCustomers.FirstOrDefault(c => c.TcNo == customer.TcNo);
        if (existing != null)
            throw new Exception($"Bu TC No ({customer.TcNo}) ile kayıtlı müşteri zaten mevcut");
    }

    // Customer update validations
    public static void ValidateForUpdate(this Customer customer)
    {
        if (customer == null)
            throw new Exception("Güncellenecek müşteri bulunamadı");

        if (customer.IsDeleted)
            throw new Exception("Silinmiş müşteri güncellenemez");

        if (customer.StatusId != 1)
            throw new Exception($"Aktif olmayan müşteri güncellenemez. Mevcut durum: {customer.StatusId}");
    }

    // Customer delete validations
    public static void ValidateForDelete(this Customer customer)
    {
        if (customer == null)
            throw new Exception("Silinecek müşteri bulunamadı");

        if (customer.IsDeleted)
            throw new Exception("Müşteri zaten silinmiş");
    }

    // General customer validations
    public static void ValidateIsActiveCustomer(this Customer customer)
    {
        if (customer == null)
            throw new Exception("Müşteri bulunamadı");

        if (customer.IsDeleted)
            throw new Exception("Müşteri silinmiş");

        if (customer.StatusId != 1)
            throw new Exception($"Müşteri aktif değil. Durum: {customer.StatusId}");
    }
}*/

