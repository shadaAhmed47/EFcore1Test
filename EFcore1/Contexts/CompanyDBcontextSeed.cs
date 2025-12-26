using EFcore1.data;
using EFcore1.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace EFcore1.Contexts
{
    internal class CompanyDBcontextSeed
    {
        public static bool DataSeeding(CompanyDBContext context)
        {
            try
            {
                if(context.Employees.Any())
                {
                    return false;
                }

                var EmployeesData = File.ReadAllText("employees.json");
                if (string.IsNullOrWhiteSpace(EmployeesData)) return false;
                var Employees = JsonSerializer.Deserialize<List<Employee>>(EmployeesData, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if(Employees is null ||Employees.Count==0) return false;

                context.Employees.AddRange(Employees);
                return context.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.InnerException?.Message);
                return false;
            }


        }
    }
}
