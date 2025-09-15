using System;
using Domain.Entities;

namespace Application.Interfaces;

public interface ICustomers : IGenericRepository<Customers,int>
{

}
