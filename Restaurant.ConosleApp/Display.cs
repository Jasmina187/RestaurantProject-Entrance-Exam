using Restaurant.Core.Controllers;
using Restaurant.Data.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant
{
    public class Display
    {
            public RestaurantController restaurantController { get; set; } = new RestaurantController();
            public void DisplayMenu()
            {
                Console.OutputEncoding = Encoding.UTF8;
                Console.InputEncoding = Encoding.UTF8;
                Console.WriteLine("     Меню за избор:       ");
                Console.WriteLine("1.Добавяне на служители");
                Console.WriteLine("2.Добавяне на клиенти");
                Console.WriteLine("3.Добавяне на маси");
                Console.WriteLine("4.Добавяне на поръчки на клиенти");
                Console.WriteLine("5.Добавяне на алергени");
                Console.WriteLine("6.Добавяне на ястие");
                Console.WriteLine("7.Добавяне на меню");
                Console.WriteLine("8.Добавяне на любимо ястие на клиент ");
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine("9.Извеждане на всичко от служители");
                Console.WriteLine("10.Извеждане на всичко от клиенти");
                Console.WriteLine("11.Извеждане на всичко от маси");
                Console.WriteLine("12.Извеждане на всичко от поръчки на клиенти");
                Console.WriteLine("13.Извеждане на всичко от алергени");
                Console.WriteLine("14.Извеждане на всичко от ястие");
                Console.WriteLine("15.Извеждане на всичко от меню");
                Console.WriteLine("16.Извеждане на всичко от любимо ястие на клиент ");
                Console.WriteLine();
                Console.WriteLine(); 
                Console.WriteLine("17.Изтриване на клиент");
                Console.WriteLine("18.Изтриване на служител");
                Console.WriteLine("19.Изтриване на маса");
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine("20.Актуализиране на елергени");
                Console.WriteLine("21.Актуализиране на ястие");
                Console.WriteLine("22.Актуализиране на служител");
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine("23.Извеждане на клиент по имейл");
                Console.WriteLine("24.Извеждане на любими ястия на клиент");
                Console.WriteLine("25.Извеждане на меню с ястия и алергени");
                Console.WriteLine("26.Извеждане на всички поръчки с клиенти и служители");
                Console.WriteLine("27.Извеждане на поръчки по маса");
                Console.WriteLine("28.Извеждане на всички клиенти,които имат направени поръчки");
                Console.WriteLine("29.Извеждане на всички служители,обслужвали поне една поръчка");
                Console.WriteLine("30. Извеждане на клиенти с поръчки над определена сума");
                Console.WriteLine("31.Извеждане на ястия по алерген");
                Console.WriteLine("32.Извеждане на всички ястия с цена над определена стойност");
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine("0.Изход");
                Console.Write("Вашият избор:");
                int choice = int.Parse(Console.ReadLine());
                while (choice != 0)
                {
                    switch (choice)
                    {
                        case 1:
                            restaurantController.AddCustomers();
                            Console.WriteLine("Успешно добавени служители");
                            break;
                        case 2:
                            restaurantController.AddEmployees();
                            Console.WriteLine("Успешно добавяне на клиенти");
                            break;
                        case 3:
                            restaurantController.AddTables();
                            Console.WriteLine("Успешно добавяне на маси");
                            break;
                        case 4:
                            restaurantController.AddCustomerOrders();
                            Console.WriteLine("Успешно добавяне на поръчки на клиенти");
                            break;
                        case 5:
                            restaurantController.AddAllergens();
                            Console.WriteLine("Успешно добавяне на алергени");
                            break;
                        case 6:
                            restaurantController.AddDish();
                            Console.WriteLine("Успешно добавено ястие");
                            break;
                        case 7:
                            restaurantController.AddMenu();
                            Console.WriteLine("Успешно добавяне на меню");
                            break;
                        case 8:
                            restaurantController.AddCustomerFavorites();
                            Console.WriteLine("Успешно добавяне на любимо ястие на клиент");
                            break;
                        case 9:
                            restaurantController.AllCustomers();
                            break;
                        case 10:
                            restaurantController.AllEmployees();
                            break;
                        case 11:
                            restaurantController.AllTables();
                            break;
                        case 12:
                            restaurantController.AllCustomerOrders();
                            break;
                        case 13:
                            restaurantController.AllAllergens();
                            break;
                        case 14:
                            restaurantController.AllDish();
                            break;
                        case 15:
                            restaurantController.AllMenu();
                            break;
                        case 16:
                            restaurantController.AllCustomerFavorites();
                            break;
                        case 17:
                            Console.WriteLine("Въведете id на клиент:");
                            int customerId = int.Parse(Console.ReadLine());
                            Console.WriteLine();
                            restaurantController.RemoveCustomer(customerId);
                            break;
                        case 18:
                            Console.WriteLine("Въведете id на служител:");
                            int employeesId = int.Parse(Console.ReadLine());
                            Console.WriteLine();
                            restaurantController.RemoveCustomer(employeesId);
                            break;
                        case 19:
                            Console.WriteLine("Въведете id на маса:");
                            int tableId = int.Parse(Console.ReadLine());
                            Console.WriteLine();
                            restaurantController.RemoveCustomer(tableId);
                            break;
                        case 20:
                            Console.WriteLine("Въведете позиция");
                            string position = Console.ReadLine();
                            Console.WriteLine();
                            Console.WriteLine("Въведете нова позиция");
                            string newPosition = Console.ReadLine();
                            Console.WriteLine();
                            restaurantController.UpdateEmployee(position, newPosition);
                            break;
                        case 21:
                            Console.WriteLine("Въведете цена на ястие");
                            decimal priceOfTheDish = decimal.Parse(Console.ReadLine());
                            Console.WriteLine();
                            Console.WriteLine("Въведете нова цена на ястие");
                            decimal newpriceOfTheDish = decimal.Parse(Console.ReadLine());
                            Console.WriteLine();
                            restaurantController.UpdateDish(priceOfTheDish, newpriceOfTheDish);
                            break;
                        case 22:
                            Console.WriteLine("Въведете имейл адрес ");
                            string email = Console.ReadLine();
                            Console.WriteLine();
                            Console.WriteLine("Въведете нов имейл адрес");
                           string newEmail = Console.ReadLine();
                            Console.WriteLine();

                            restaurantController.UpdateCustomer(email, newEmail);
                    
                            break;
                        case 23:
                            Console.WriteLine("Въведете имейл адрес ");
                            string email2= Console.ReadLine();
                            foreach (var item in restaurantController.GetCustomerByEmail(email2))
                            {
                                Console.WriteLine(item);
                            }
                            break;
                        case 24:
                            Console.WriteLine("Въведете id на клиент ");
                            int customerId2 = int.Parse(Console.ReadLine());
                            foreach (var item in restaurantController.GetCustomerFavorites(customerId2))
                            {
                                Console.WriteLine(item);
                            }
                            break;
                        case 25:
                      
                            foreach (var item in restaurantController.GetMenuWithAllergens())
                            {
                                Console.WriteLine(item);
                            }
                            break;
                        case 26:
                            foreach (var item in restaurantController.GetAllOrdersWithCustomersAndEmployees())
                            {
                                Console.WriteLine(item);
                            }
                            break;
                        case 27:
                            Console.WriteLine("Въведете id на маса ");
                            int tableId2 = int.Parse(Console.ReadLine());
                            foreach (var item in restaurantController.GetOrdersByTableId(tableId2))
                            {
                                Console.WriteLine(item);
                            }
                            break;
                        case 28:
                            foreach (var item in restaurantController.GetCustomersWithOrders())
                            {
                                Console.WriteLine(item);
                            }
                            break;
                        case 29:
                            foreach (var item in restaurantController.GetEmployeesWithOrders())
                            {
                                Console.WriteLine(item);
                            }
                            break;
                        case 30:
                            Console.WriteLine("Въведете минимална обща сума ");
                            decimal minTotalAmount = decimal.Parse(Console.ReadLine());
                            foreach (var item in restaurantController.GetHighPayingCustomers(minTotalAmount))
                            {
                                Console.WriteLine(item);
                            }
                            break;
                        case 31:
                            Console.WriteLine("Въведете име на алерген");
                             string allergenName = Console.ReadLine();
                            foreach (var item in restaurantController.GetDishesByAllergen(allergenName))
                            {
                                Console.WriteLine(item);
                            }
                            break;
                        case 32:
                            Console.WriteLine("Въведете минимална цена");
                            decimal minPrice = decimal.Parse(Console.ReadLine());
                            foreach (var item in restaurantController.GetExpensiveDishes(minPrice))
                            {
                                Console.WriteLine(item);
                            }
                            break;
                        case 0:
                            return;
                        default:
                            Console.WriteLine("Невалидна команда!");
                            break;
                    }
                    Console.WriteLine();
                    Console.WriteLine();
                    Console.WriteLine("     Меню за избор:       ");
                    Console.WriteLine("1.Добавяне на служители");
                    Console.WriteLine("2.Добавяне на клиенти");
                    Console.WriteLine("3.Добавяне на маси");
                    Console.WriteLine("4.Добавяне на поръчки на клиенти");
                    Console.WriteLine("5.Добавяне на алергени");
                    Console.WriteLine("6.Добавяне на ястие");
                    Console.WriteLine("7.Добавяне на меню");
                    Console.WriteLine("8.Добавяне на любимо ястие на клиент ");
                    Console.WriteLine("9.Извеждане на всичко от служители");
                    Console.WriteLine("10.Извеждане на всичко от клиенти");
                    Console.WriteLine("11.Извеждане на всичко от маси");
                    Console.WriteLine("12.Извеждане на всичко от поръчки на клиенти");
                    Console.WriteLine("13.Извеждане на всичко от алергени");
                    Console.WriteLine("14.Извеждане на всичко от ястие");
                    Console.WriteLine("15.Извеждане на всичко от меню");
                    Console.WriteLine("16.Извеждане на всичко от любимо ястие на клиент ");
                    Console.WriteLine("17.Изтриване на клиент");
                    Console.WriteLine("18.Изтриване на служител");
                    Console.WriteLine("19.Изтриване на маса");
                    Console.WriteLine("20.Актуализиране на елергени");
                    Console.WriteLine("21.Актуализиране на ястие");
                    Console.WriteLine("22.Актуализиране на служител");
                    Console.WriteLine("23.Извеждане на клиент по имейл");
                    Console.WriteLine("24.Извеждане на любими ястия на клиент");
                    Console.WriteLine("25.Извеждане на меню с ястия и алергени");
                    Console.WriteLine("26.Извеждане на всички поръчки с клиенти и служители");
                    Console.WriteLine("27.Извеждане на поръчки по маса");
                    Console.WriteLine("28.Извеждане на всички клиенти,които имат направени поръчки");
                    Console.WriteLine("29.Извеждане на всички служители,обслужвали поне една поръчка");
                    Console.WriteLine("30. Извеждане на клиенти с поръчки над определена сума");
                    Console.WriteLine("31.Извеждане на ястия по алерген");
                    Console.WriteLine("32.Извеждане на всички ястия с цена над определена стойност");
                    Console.WriteLine("0.Изход");
                    Console.Write("Вашият избор:");
                    choice = int.Parse(Console.ReadLine());

                }
            }
    }
}
