using AutoMapper;
using Azure.Core;
using BloodBank.BLL.DTOs;
using BloodBank.DAL.Models;
using BloodBank.DAL.Repositories;
namespace BloodBank.BLL.Services;

public class AdminService(IUserRepository users,IBloodRequestRepository requests,IProfileRepository profile) : IAdminService
{
    public Task<List<User>> GetAdminsAsync() => users.GetByRoleAsync("Admin");
    
    public async Task<List<User>> GetNonAdminsAsync(string? role)
    {
        var usersList = await users.GetAllAsync();

        if (string.IsNullOrEmpty(role) || role == "All")
        {
            return usersList
                .Where(x => x.Role == "Donor" || x.Role == "Receiver")
                .ToList();
        }

        return usersList
            .Where(x => x.Role == role &&
                       (x.Role == "Donor" || x.Role == "Receiver"))
            .ToList();
    }

    public Task<User?> GetByIdAsync(Guid id) => users.GetByIdAsync(id);
    public async Task<bool> UpdateAsync(User input)
    {
        var item = await users.GetByIdAsync(input.Id);
        
        if (item == null) return false;
        
        item.UserName = input.UserName; 
        item.Email = input.Email; 
        item.PhoneNumber = input.PhoneNumber; 
        item.Location = input.Location;
        
        await users.UpdateAsync(item); 
        return true;
    }
    public async Task<(bool Success, string? Error)> DeleteAsync(Guid id)
    {
        var item = await users.GetByIdAsync(id); if (item == null) return (false, null);
        if (item.Role == "Admin" && await users.CountByRoleAsync("Admin") <= 1) return (false, "Must Have atleast one admin. Can't Delete.");
        await users.DeleteAsync(item); return (true, null);
    }

    public async Task<AdminDashboardDTO?> GetDashboardAsync(Guid id)
    {
        // Get all users
        var allUsers = await users.GetAllAsync();

        // Find the logged-in admin
        var admin = allUsers.FirstOrDefault(u => u.Id == id);

        if (admin == null || admin.Role != "Admin")
        {
            return null;
        }

        // Get all blood requests
        var allRequests = await requests.GetAllAsync();

        var profileinfo = await profile.GetByUserIdAsync(id);
        Console.WriteLine($"Admin ID: {id}");
        Console.WriteLine($"Profile Found: {profileinfo != null}");
        Console.WriteLine($"Image Path: {profileinfo?.ProfileImage}");

        return new AdminDashboardDTO
        {
            // Admin Details
            Name = admin.UserName,
            Email = admin.Email,
            PhoneNumber = admin.PhoneNumber,
            ProfileImage = profileinfo?.ProfileImage,



            // User Statistics
            TotalDonors = allUsers.Count(u => u.Role == "Donor"),
            TotalAdmins = allUsers.Count(u => u.Role == "Admin"),
            TotalReceivers = allUsers.Count(u => u.Role == "Receiver"),

            // Request Statistics
            TotalRequests = allRequests.Count,
            AcceptedRequests = allRequests.Count(r => r.Status == "Accepted"),
            PendingRequests = allRequests.Count(r => r.Status == "Pending"),
            CompletedRequests=allRequests.Count(r=>r.Status=="Completed")
        };

        

    }

}
