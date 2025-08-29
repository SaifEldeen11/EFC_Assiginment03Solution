using EFC_Assiginment03.Models2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CompleteTheDemo.DataSeeding
{
    internal static class CompanyDataSeeding
    {
        public static bool DataSeeding(CompanyDbContext context)
        {
            try
            {
                if (!context.Employees.Any())
                {
                    var empData = File.ReadAllText("files\\employees.json");
                    var emp = JsonSerializer.Deserialize<List<Employee>>(empData);
                    if (emp?.Count > 0)
                    {
                        context.AddRange(emp);
                    }
                }
                    return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
