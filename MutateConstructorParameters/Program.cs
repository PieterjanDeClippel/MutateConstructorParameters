// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

public interface ICustomerRepository
{
    void AddCustomer(string name, string email);
}

public class CustomerRepositoryStub : ICustomerRepository
{
    public void AddCustomer(string name, string email)
    {
        // Stub implementation for testing
        Console.WriteLine($"Customer added: {name}, {email}");
    }
}

public class CustomerService(ICustomerRepository customerRepository)
{
    public void CreateCustomer(string name, string email)
    {
        // Let's just use another class for the customerRepository
        customerRepository = new CustomerRepositoryStub();

        // Business logic for creating a customer
        customerRepository.AddCustomer(name, email);
    }
}