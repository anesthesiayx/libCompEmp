using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libCompEmp
{
    public class CEFactory : IDisposable
    {
        private readonly Repository _repo;
        private bool _disposed;

        public CEFactory(Repository repository)
        {
            _repo = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public Company CreateCompany(string companyName)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (string.IsNullOrWhiteSpace(companyName))
                throw new ArgumentException("Name cannot be null or empty.", nameof(companyName));

            int newId = _repo.Context.Companies.Count == 0
                ? 1
                : _repo.Context.Companies.Max(c => c.Id) + 1;

            var company = new Company(companyName, newId);
            _repo.Context.Companies.Add(company);
            return company;
        }

        public Employee? CreateEmployee(string employeeName, int companyId)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (string.IsNullOrWhiteSpace(employeeName))
                return null;

            var company = _repo.GetCompany(companyId);
            if (company is null)
                return null;

            return CreateEmployeeInternal(employeeName, company);
        }

        public Employee? CreateEmployee(string employeeName, Company company)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (company is null)
                return null;

            if (string.IsNullOrWhiteSpace(employeeName))
                return null;

            // Ensure company is in context
            var existing = _repo.GetCompany(company.Id);
            if (existing is null)
                return null;

            return CreateEmployeeInternal(employeeName, existing);
        }

        private Employee CreateEmployeeInternal(string employeeName, Company company)
        {
            int newId = company.Employees.Count == 0
                ? 1
                : company.Employees.Max(e => e.Id) + 1;

            var employee = new Employee(employeeName, newId, company);
            company.Employees.Add(employee);
            return employee;
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;
            GC.SuppressFinalize(this);
        }
    }
}