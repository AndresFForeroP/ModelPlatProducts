using System;
using Domain.Entities;

namespace Application.Interfaces;

public interface ICountries : IGenericRepository<Countries,string>
{

}
