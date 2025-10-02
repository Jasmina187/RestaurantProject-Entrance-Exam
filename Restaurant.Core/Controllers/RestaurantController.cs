using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Restaurant.Data.Data;
using Restaurant.Data.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Core.Controllers
{
    public class RestaurantController
    {
        public RestaurantDbContext Context { get; set; } = new RestaurantDbContext();
        public void AddCustomers()
        {
            string file = "customers.txt";
            using (StreamReader sr = new StreamReader(file, System.Text.Encoding.UTF8))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] data = line.Split(',').ToArray();
                    Customers customers = new Customers()
                    {
                        FirstName = data[0],
                        LastName = data[1],
                        PhoneNumber = data[2],
                        Email = data[3]
                    };
                    Context.Customers.Add(customers);
                }

            }
            Context.SaveChanges();

        }
        public void AddEmployees()
        {
            string file = "employees.txt";
            using (StreamReader sr = new StreamReader(file, System.Text.Encoding.UTF8))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] data = line.Split(',').ToArray();
                    Employees employees = new Employees()
                    {
                        FirstName = data[0],
                        LastName = data[1],
                        Position = data[2],
                        PhoneNumber = data[3],
                        Email = data[4]
                    };
                    Context.Employees.Add(employees);
                }
            }
            Context.SaveChanges();
        }
        public void AddTables()
        {
            string file = "tables.txt";
            using (StreamReader sr = new StreamReader(file, System.Text.Encoding.UTF8))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] data = line.Split(',').ToArray();
                    Tables tables = new Tables()
                    {
                        TableNumber = int.Parse(data[0]),
                        CapacityOfTheTable = int.Parse(data[1]),
                        StatusOfTheTable = data[2],
                    };
                    Context.Tables.Add(tables);
                }
            }
            Context.SaveChanges();
        }
        public void AddCustomerOrders()
        {
            string file = "customer_orders.txt";
            using (StreamReader sr = new StreamReader(file, System.Text.Encoding.UTF8))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] data = line.Split(',').ToArray();
                    Tables tables = Context.Tables.FirstOrDefault(x => x.TableId == int.Parse(data[0]));
                    Employees employees = Context.Employees.FirstOrDefault(x => x.EmployeesId == int.Parse(data[1]));
                    Customers customers = Context.Customers.FirstOrDefault(x => x.CustomerId == int.Parse(data[2]));
                    if (tables != null || employees != null || customers != null)
                    {
                        CustomerOrders customerOrders = new CustomerOrders()
                        {
                            Table_Id = int.Parse(data[0]),
                            Tables = tables,
                            Employees_Id = int.Parse(data[1]),
                            Employees = employees,
                            Customer_Id = int.Parse(data[2]),
                            Customers = customers,
                            OrderDate = DateTime.Parse(data[3]),
                            TotalAmount = decimal.Parse(data[4])
                        };
                        Context.CustomerOrders.Add(customerOrders);
                    }
                    else
                    {
                        CustomerOrders customerOrders = new CustomerOrders()
                        {

                            Table_Id = int.Parse(data[0]),

                            Employees_Id = int.Parse(data[1]),

                            Customer_Id = int.Parse(data[2]),
                            OrderDate = DateTime.Parse(data[3]),
                            TotalAmount = decimal.Parse(data[4])
                        };
                        Context.CustomerOrders.Add(customerOrders);
                    }
                }
            }
            Context.SaveChanges();
        }
        public void AddAllergens()
        {
            string file = "allergens.txt";
            using (StreamReader sr = new StreamReader(file, System.Text.Encoding.UTF8))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] data = line.Split(',').ToArray();
                    Allergens allergens = new Allergens()
                    {
                        AllergenName = data[0]
                    };
                    Context.Allergens.Add(allergens);
                }
            }
            Context.SaveChanges();
        }
        public void AddDish()
        {
            string file = "dish.txt";
            using (StreamReader sr = new StreamReader(file, System.Text.Encoding.UTF8))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] data = line.Split(',').ToArray();
                    Dish dish = new Dish()
                    {
                        NameOfTheDish = data[0],
                        DescriptionOfTheDish = data[1],
                        PriceOfTheDish = decimal.Parse(data[2]),
                        CategoryOfTheDish = data[3]
                    };
                    Context.Dish.Add(dish);
                }
            }
            Context.SaveChanges();
        }

        public void AddMenu()
        {
            string file = "menu.txt";
            using (StreamReader sr = new StreamReader(file, System.Text.Encoding.UTF8))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] data = line.Split(',').ToArray();
                    Dish dish = Context.Dish.FirstOrDefault(x => x.DishId == int.Parse(data[0]));
                    Allergens allergens = Context.Allergens.FirstOrDefault(x => x.AllergenId == int.Parse(data[1]));
                    if (dish != null || allergens != null)
                    {
                        Menu menu = new Menu()
                        {
                            DishId = int.Parse(data[0]),
                            Dish = dish,
                            AllergenId = int.Parse(data[1]),
                            Allergens = allergens,
                        };
                        Context.Menu.Add(menu);
                    }
                    else
                    {
                        Menu menu = new Menu()
                        {
                            DishId = int.Parse(data[0]),
                            Dish = dish,
                            AllergenId = int.Parse(data[1]),
                            Allergens = allergens,
                        };
                        Context.Menu.Add(menu);
                    }

                }
            }
            Context.SaveChanges();
        }
        public void AddCustomerFavorites()
        {
            string file = "customer_favorites.txt";
            using (StreamReader sr = new StreamReader(file, System.Text.Encoding.UTF8))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] data = line.Split(',').ToArray();
                    Customers customers = Context.Customers.FirstOrDefault(x => x.CustomerId == int.Parse(data[0]));
                    Dish dish = Context.Dish.FirstOrDefault(x => x.DishId == int.Parse(data[1]));
                    if (customers != null || dish != null)
                    {
                        CustomerFavorites customerFavorites = new CustomerFavorites()
                        {
                            CustomerId = int.Parse(data[0]),
                            Customers = customers,
                            DishId = int.Parse(data[1]),
                            Dish = dish
                        };
                        Context.CustomerFavorites.Add(customerFavorites);
                    }
                    else
                    {
                        CustomerFavorites customerFavorites = new CustomerFavorites()
                        {
                            CustomerId = int.Parse(data[0]),
                            DishId = int.Parse(data[1])
                        };
                        Context.CustomerFavorites.Add(customerFavorites);
                    }
                }
            }
            Context.SaveChanges();
        }
        public List<string> AllAllergens()
        {
            return Context.Allergens.Select(x => $"{x.AllergenName} {x.AllergenId}").ToList();
        }
        public List<string> AllCustomerFavorites()
        {
            return Context.CustomerFavorites.Select(item => $"{item.CustomerId} {item.DishId}").ToList();

        }
        public List<string> AllCustomerOrders()
        {
            return Context.CustomerOrders.Select(item => $"{item.CustomerOrderId} {item.Table_Id} {item.Employees_Id} {item.Customer_Id} {item.OrderDate} {item.TotalAmount}").ToList();
        }
        public List<string> AllCustomers()
        {
                return Context.Customers.Select(item => $"{item.CustomerId} {item.FirstName} {item.LastName} {item.PhoneNumber} {item.Email}").ToList();
        }
        public List<string> AllDish()
        {
                return Context.Dish.Select(item => $"{item.DishId} {item.NameOfTheDish} {item.DescriptionOfTheDish} {item.PriceOfTheDish} {item.CategoryOfTheDish}").ToList();
        }
        public List<string> AllEmployees()
        {
                return Context.Employees.Select(item => $"{item.EmployeesId} {item.FirstName} {item.LastName} {item.Position} {item.PhoneNumber} {item.Email}").ToList();
        }
        public List<string> AllMenu()
        {
                return Context.Menu.Select(item => $"{item.DishId} {item.AllergenId}").ToList();
        }
        public List<string> AllTables()
        {
            return Context.Tables.Select(item => $"{item.TableId} {item.TableNumber} {item.CapacityOfTheTable} {item.StatusOfTheTable}").ToList();
        }
        public void RemoveCustomer(int customerId)
        {
            Customers customers = Context.Customers.FirstOrDefault(x => x.CustomerId == customerId);
            if (customers != null)
            {
                Context.Customers.Remove(customers);
                Context.SaveChanges();
            }
            else
            {
                Console.WriteLine($"Customer with ID {customerId} was not found.");
            }
        }
        public void RemoveEmployee(int employeesId)
        {
            Employees employees = Context.Employees.FirstOrDefault(x => x.EmployeesId == employeesId);
            if (employees != null)
            {
                Context.Employees.Remove(employees);
                Context.SaveChanges();
            }
            else
            {
                Console.WriteLine($"Employee with ID {employeesId} was not found.");
            }
        }
        public void RemoveTable(int tableId)
        {
            Tables tables = Context.Tables.FirstOrDefault(x => x.TableId == tableId);
            if (tables != null)
            {
                Context.Tables.Remove(tables);
                Context.SaveChanges();
            }
            else
            {
                Console.WriteLine($"Table with ID {tableId} was not found.");
            }
           
        }

        public void UpdateEmployee(string position, string newPosition)
        {
            Employees employees = Context.Employees.FirstOrDefault(x => x.Position == position);
            if (employees != null)
            {
                employees.Position = newPosition;
                Context.SaveChanges();
            }
            else
            {
                Console.WriteLine($"Employee with position {position} was not found.");
            }
        }
        public void UpdateDish(decimal priceOfTheDish, decimal newpriceOfTheDish)
        {
            Dish dish = Context.Dish.FirstOrDefault(x => x.PriceOfTheDish == priceOfTheDish);
            if (dish != null)
            {
                dish.PriceOfTheDish = newpriceOfTheDish;
                Context.SaveChanges();
            }
            else
            {
                Console.WriteLine($"Dish with priceOfTheDish {priceOfTheDish} was not found.");
            }
        }
        public void UpdateCustomer(string email, string newEmail)
        {
            Customers customers = Context.Customers.FirstOrDefault(x => x.Email == email);
            if (customers != null)
            {
                customers.Email = newEmail;
                Context.SaveChanges();
            }
            else
            {
                Console.WriteLine($"Customers with email {email} was not found.");
            }
        }
        public List<string> GetCustomerByEmail(string email)
        {
            return Context.Customers.Where(x => x.Email == email).Select(x => $"{x.FirstName} {x.LastName}").ToList();
        }
        public List<string> GetCustomerFavorites(int customerId)
        {
            return Context.CustomerFavorites.Where(x => x.CustomerId == customerId).Include(x => x.Dish).Select(x => $"Любимо ястие: {x.Dish.NameOfTheDish}").ToList();
        }
        public List<string> GetMenuWithAllergens()
        {
            return Context.Menu.Include(x => x.Dish).Include(x => x.Allergens).Select(x => $"Ястие:{x.Dish.NameOfTheDish} | Алерген: {x.Allergens.AllergenName} ").ToList();
        }
        public List<string> GetAllOrdersWithCustomersAndEmployees()
        {
            return Context.CustomerOrders
                .Include(x => x.Customers)
                .Include(x => x.Employees)
                .Select(x => $"Поръчка: {x.CustomerOrderId} | Клиент: {x.Customers.FirstName} {x.Customers.LastName} | Обслужен от: {x.Employees.FirstName} {x.Employees.LastName} | Сума: {x.TotalAmount}")
                .ToList();
        }
        public List<string> GetOrdersByTableId(int tableId)
        {
            return Context.CustomerOrders
                .Include(x => x.Tables)
                .Where(x => x.Table_Id == tableId)
                .Select(x => $"Поръчка №{x.CustomerOrderId} | Дата: {x.OrderDate:d} | Сума: {x.TotalAmount}")
                .ToList();
        }
        public List<string> GetCustomersWithOrders()
        {
            return Context.CustomerOrders
                .Include(x => x.Customers)
                .Select(x => $"{x.Customers.FirstName} {x.Customers.LastName}")
                .Distinct()
                .ToList();
        }
        public List<string> GetEmployeesWithOrders()
        {
            return Context.CustomerOrders
                .Include(x => x.Employees)
                .Select(x => $"{x.Employees.FirstName} {x.Employees.LastName}")
                .Distinct()
                .ToList();
        }
        public List<string> GetHighPayingCustomers(decimal minTotalAmount)
        {
            return Context.CustomerOrders
                .Where(x => x.TotalAmount >= minTotalAmount)
                .Include(x => x.Customers)
                .Select(x => $"{x.Customers.FirstName} {x.Customers.LastName} | Сума: {x.TotalAmount}")
                .ToList();
        }
        public List<string> GetDishesByAllergen(string allergenName)
        {
            return Context.Menu
                .Include(x => x.Dish)
                .Include(x => x.Allergens)
                .Where(x => x.Allergens.AllergenName == allergenName)
                .Select(x => $"Ястие: {x.Dish.NameOfTheDish}")
                .ToList();
        }
        public List<string> GetExpensiveDishes(decimal minPrice)
        {
            return Context.Dish
                .Where(x => x.PriceOfTheDish >= minPrice)
                .Select(x => $"{x.NameOfTheDish} | Цена: {x.PriceOfTheDish}")
                .ToList();
        }
    }
}
