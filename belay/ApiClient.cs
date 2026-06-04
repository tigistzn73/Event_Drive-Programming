using Microsoft.EntityFrameworkCore;
using MyApp.API.DTOs;
using MyApp.DATA.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace belay
{
    public class ApiClient
    {
        // =========================================
        // HTTP CLIENT
        // =========================================
        private readonly HttpClient _http;

        private readonly JsonSerializerOptions _options;

        private string _token;

        // =========================================
        // CONSTRUCTOR
        // =========================================
        public ApiClient()
        {
            _http = new HttpClient(
                new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback =
                        HttpClientHandler
                        .DangerousAcceptAnyServerCertificateValidator
                });

            _http.BaseAddress =
                new Uri("https://localhost:7185/api/");

            _options =
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
        }

        // =========================================
        // TOKEN
        // =========================================
        public void SetToken(string token)
        {
            _token = token;

            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    token);
        }

        // =========================================
        // LOGIN
        // =========================================
        public async Task<UserDto?> Login(
            LoginDto dto)
        {
            try
            {
                var response =
                    await _http.PostAsJsonAsync(
                        "Auth/login",
                        dto);

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Login Failed");

                    return null;
                }

                return await response.Content
                    .ReadFromJsonAsync<UserDto>();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                return null;
            }
        }

        // =========================================
        // REGISTER
        // =========================================
        public async Task<bool> RegisterAsync(
            CreateUserDto dto)
        {
            try
            {
                var response =
                    await _http.PostAsJsonAsync(
                        "User",
                        dto);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                return false;
            }
        }

        // =========================================
        // GET USERS
        // =========================================
        public async Task<List<UserDto>>
            GetUsersAsync()
        {
            try
            {
                return await _http
                    .GetFromJsonAsync<List<UserDto>>(
                        "User");
            }
            catch
            {
                return new List<UserDto>();
            }
        }

        // =========================================
        // GET USER
        // =========================================
        public async Task<UserDto>
            GetUserAsync(int id)
        {
            try
            {
                return await _http
                    .GetFromJsonAsync<UserDto>(
                        $"User/{id}");
            }
            catch
            {
                return null;
            }
        }

        // =========================================
        // GET CATEGORIES
        // =========================================
        public async Task<List<CategoryDto>>
            GetCategoriesAsync()
        {
            try
            {
                return await _http
                    .GetFromJsonAsync<List<CategoryDto>>(
                        "Category");
            }
            catch
            {
                return new List<CategoryDto>();
            }
        }

        // =========================================
        // GET MENU
        // =========================================
        public async Task<List<MenuItemDto>>
            GetMenuAsync()
        {
            try
            {
                return await _http
                    .GetFromJsonAsync<List<MenuItemDto>>(
                        "Menu");
            }
            catch
            {
                return new List<MenuItemDto>();
            }
        }

        // =========================================
        // GET MENU BY CATEGORY
        // =========================================
        public async Task<List<MenuItemDto>>
            GetMenuByCategoryAsync(
                int categoryId)
        {
            try
            {
                return await _http
                    .GetFromJsonAsync<List<MenuItemDto>>(
                        $"Menu/category/{categoryId}");
            }
            catch
            {
                return new List<MenuItemDto>();
            }
        }

        // =========================================
        // CREATE MENU
        // =========================================
        public async Task<bool> CreateMenuAsync(
            CreateMenuItemDto dto)
        {
            try
            {
                var response =
                    await _http.PostAsJsonAsync(
                        "Menu",
                        dto);

                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // =========================================
        // UPDATE MENU
        // =========================================
        public async Task<bool> UpdateMenuAsync(
            int id,
            CreateMenuItemDto dto)
        {
            try
            {
                var response =
                    await _http.PutAsJsonAsync(
                        $"Menu/{id}",
                        dto);

                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // =========================================
        // DELETE MENU
        // =========================================
        public async Task<bool> DeleteMenuAsync(
            int id)
        {
            try
            {
                var response =
                    await _http.DeleteAsync(
                        $"Menu/{id}");

                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // =========================================
        // ADD TO CART
        // =========================================
        public async Task<bool> AddToCartAsync(
            AddToCartDto dto)
        {
            try
            {
                var response =
                    await _http.PostAsJsonAsync(
                        "Cart/add",
                        dto);

                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // =========================================
        // GET CART
        // =========================================
        public async Task<CartDto>
            GetCartAsync(int userId)
        {
            try
            {
                return await _http
                    .GetFromJsonAsync<CartDto>(
                        $"Cart/{userId}");
            }
            catch
            {
                return null;
            }
        }

        // =========================================
        // CLEAR CART
        // =========================================
        public async Task<bool>
            ClearCartAsync(int userId)
        {
            try
            {
                var response =
                    await _http.DeleteAsync(
                        $"Cart/clear/{userId}");

                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // =========================================
        // REMOVE FROM CART
        // =========================================
        public async Task<bool>
            RemoveFromCartAsync(
                int userId,
                int menuItemId)
        {
            try
            {
                var response =
                    await _http.DeleteAsync(
                        $"Cart/{userId}/{menuItemId}");

                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // =========================================
        // UPDATE QUANTITY
        // =========================================
        public async Task<bool>
            UpdateQuantityAsync(
                int userId,
                int menuItemId,
                int quantity)
        {
            try
            {
                var response =
                    await _http.PutAsync(
                        $"Cart/{userId}/{menuItemId}/{quantity}",
                        null);

                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // =========================================
        // CREATE ORDER
        // =========================================
        public async Task<OrderDto>
            CreateOrderAsync(
            CreateOrderDto dto)
        {
            try
            {
                var response =
                    await _http.PostAsJsonAsync(
                        "Order",
                        dto);

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Create Order Failed");

                    return null;
                }

                return await response.Content
                    .ReadFromJsonAsync<OrderDto>();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                return null;
            }
        }

        // GET ALL ORDERS
        // =====================================
        public async Task<List<OrderDto>?> GetOrdersAsync()
        {
            try
            {
                return await _http
                    .GetFromJsonAsync<List<OrderDto>>(
                        "Order");
            }
            catch
            {
                return new List<OrderDto>();
            }
        }

        // =====================================
        // GET ORDER BY ID
        // =====================================
        public async Task<OrderDto?> GetByIdAsync(
            int id)
        {
            try
            {
                return await _http
                    .GetFromJsonAsync<OrderDto>(
                        $"Order/{id}");
            }
            catch
            {
                return null;
            }
        }
        // =========================================
        // UPDATE ORDER STATUS
        // =========================================
        public async Task<bool>
            UpdateOrderStatusAsync(
            UpdateOrderStatusDto dto)
        {
            try
            {
                var response =
                    await _http.PutAsJsonAsync(
                        "Order/status",
                        dto);

                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // =========================================
        // CREATE PAYMENT
        // =========================================
        public async Task<PaymentDto>
            CreatePaymentAsync(
            CreatePaymentDto dto)
        {
            try
            {
                var response =
                    await _http.PostAsJsonAsync(
                        "Payment",
                        dto);

                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                return await response.Content
                    .ReadFromJsonAsync<PaymentDto>();
            }
            catch
            {
                return null;
            }
        }

        // =========================================
        // GET PAYMENTS
        // =========================================
        public async Task<List<PaymentDto>>
            GetPaymentsAsync()
        {
            try
            {
                return await _http
                    .GetFromJsonAsync<List<PaymentDto>>(
                        "Payment");
            }
            catch
            {
                return new List<PaymentDto>();
            }
        }

        // =========================================
        // GET PAYMENT BY ORDER
        // =========================================
        public async Task<PaymentDto>
            GetPaymentByOrderIdAsync(
            int orderId)
        {
            try
            {
                return await _http
                    .GetFromJsonAsync<PaymentDto>(
                        $"Payment/order/{orderId}");
            }
            catch
            {
                return null;
            }
        }


        // =========================================
        // GET INCOMING ORDERS
        // =========================================
        public async Task<List<OrderDto>>
            GetIncomingOrdersAsync()
        {
            try
            {
                var result =
                    await _http.GetFromJsonAsync
                    <List<OrderDto>>(
                        "Order/incoming");

                return result ??
                    new List<OrderDto>();
            }
            catch
            {
                return new List<OrderDto>();
            }
        }

        // =========================================
        // GET PREPARING ORDERS
        // =========================================
        public async Task<List<OrderDto>>
            GetPreparingOrdersAsync()
        {
            try
            {
                var result =
                    await _http.GetFromJsonAsync
                    <List<OrderDto>>(
                        "Order/preparing");

                return result ??
                    new List<OrderDto>();
            }
            catch
            {
                return new List<OrderDto>();
            }
        }

        // =========================================
        // GET READY ORDERS
        // =========================================
        public async Task<List<OrderDto>>
            GetReadyOrdersAsync()
        {
            try
            {
                var result =
                    await _http.GetFromJsonAsync
                    <List<OrderDto>>(
                        "Order/ready");

                return result ??
                    new List<OrderDto>();
            }
            catch
            {
                return new List<OrderDto>();
            }
        }

        // =========================================
        // GET COMPLETED ORDERS
        // =========================================
        public async Task<List<OrderDto>>
            GetCompletedOrdersAsync(
            DateTime date)
        {
            try
            {
                string formattedDate =
                    date.ToString(
                        "yyyy-MM-dd");

                var result =
                    await _http.GetFromJsonAsync
                    <List<OrderDto>>
                    (
                        $"Order/completed?date={formattedDate}"
                    );

                return result ??
                    new List<OrderDto>();
            }
            catch
            {
                return new List<OrderDto>();
            }
        }

        // =========================================
        // UPDATE ORDER STATUS
        // =========================================
        public async Task<bool>
            UpdateOrderStatusAsync(
            int orderId,
            string status)
        {
            try
            {
                UpdateOrderStatusDto dto =
                    new UpdateOrderStatusDto
                    {
                        OrderId = orderId,
                        Status = status
                    };

                var response =
                    await _http.PutAsJsonAsync(
                        "Order/status",
                        dto);

                return response
                    .IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }






        // ========================================
        // CREATE USER
        // ========================================
        public async Task<bool> CreateUserAsync(
            CreateUserDto dto)
        {
            try
            {
                HttpResponseMessage response =
                    await _http.PostAsJsonAsync(
                        "User",
                        dto);

                // =========================
                // SHOW API ERROR
                // =========================

                if (!response.IsSuccessStatusCode)
                {
                    string error =
                        await response.Content
                        .ReadAsStringAsync();

                    MessageBox.Show(
                        "API ERROR:\n\n" + error);

                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);

                return false;
            }
        }
        public async Task<bool> DeleteUserAsync(
    int id)
        {
            try
            {
                HttpResponseMessage response =
                    await _http.DeleteAsync(
                        $"User/{id}");

                if (!response.IsSuccessStatusCode)
                {
                    string error =
                        await response.Content
                        .ReadAsStringAsync();

                    MessageBox.Show(
                        "DELETE ERROR:\n\n" + error);

                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);

                return false;
            }
        }



        // =====================================
        // GET CURRENT USER
        // =====================================

        public async Task<UserDto> GetCurrentUserAsync()
        {
            try
            {
                return await _http
                    .GetFromJsonAsync<UserDto>(
                        "User/1");
            }
            catch
            {
                return null;
            }
        }

        // =====================================
        // UPDATE PROFILE
        // =====================================

        public async Task<bool> UpdateProfileAsync(
            UpdateProfileDto dto)
        {
            try
            {
                var response =
                    await _http.PutAsJsonAsync(
                        "User/profile/1",
                        dto);

                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // =====================================
        // CHANGE PASSWORD
        // =====================================

        public async Task<bool> ChangePasswordAsync(
            ChangePasswordDto dto)
        {
            try
            {
                var response =
                    await _http.PutAsJsonAsync(
                        "User/change-password",
                        dto);

                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // =====================================
        // GET RESTAURANT
        // =====================================

        public async Task<RestaurantDto> GetRestaurantAsync()
        {
            try
            {
                return await _http
                    .GetFromJsonAsync<RestaurantDto>(
                        "Restaurant");
            }
            catch
            {
                return null;
            }
        }

        // =====================================
        // UPDATE RESTAURANT
        // =====================================

        public async Task<bool> UpdateRestaurantAsync(
            RestaurantDto dto)
        {
            try
            {
                var response =
                    await _http.PutAsJsonAsync(
                        "Restaurant",
                        dto);

                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // =====================================
        // UPDATE SYSTEM SETTINGS
        // =====================================

        public async Task<bool> UpdateSystemSettingsAsync(
            SystemSettingsDto dto)
        {
            try
            {
                var response =
                    await _http.PutAsJsonAsync(
                        "Settings",
                        dto);

                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }





    }
}