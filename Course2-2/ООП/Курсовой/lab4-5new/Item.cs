using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using lab4_5;
using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.Input;
using System.Text.Json;
using System.Windows;
using lab4_5.ViewModels;
using System.Windows.Input;
using System.ComponentModel;

public class AppDbContext : DbContext
{
    public DbSet<Item> Items { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<Reply> Reviews { get; set; }
    public DbSet<Waiting> Waiting { get; set; }
    public DbSet<Notification> Notification { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=LALL\\SQLEXPRESS;Database=OOPCourse;Trusted_Connection=True;TrustServerCertificate=True;");
    }
}
public class Item : INotifyPropertyChanged
{
    public static readonly string[] Countries = { "China", "Russia", "USA", "Belarus", "Ukraine", "German", "England", "Brazil" };

    public enum COUNTRY { NotSelected = -1, China, Russia, USA, Belarus, Ukraine, German, England, Brazil }

    private string name = string.Empty;
    [Key]
    public string Name
    {
        get => name;
        set => SetField(ref name, value);
    }

    private double price;
    public double Price
    {
        get => price;
        set => SetField(ref price, value);
    }

    private string sDescription = string.Empty;
    public string SDescription
    {
        get => sDescription;
        set => SetField(ref sDescription, value);
    }

    private string fDescription = string.Empty;
    public string FDescription
    {
        get => fDescription;
        set => SetField(ref fDescription, value);
    }

    private int amount;
    public int Amount
    {
        get => amount;
        set => SetField(ref amount, value);
    }

    private COUNTRY country = COUNTRY.NotSelected;
    public COUNTRY Country
    {
        get => country;
        set => SetField(ref country, value);
    }

    private bool available;
    public bool Available
    {
        get => available;
        set => SetField(ref available, value);
    }

    private string? photoName;
    public string? PhotoName
    {
        get => photoName;
        set => SetField(ref photoName, value);
    }


    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value!;
        OnPropertyChanged(propertyName);
        return true;
    }
    public static COUNTRY ReturnIndex(string country)
    {
        for (int i = 0; i < Countries.Length; i++) 
            if (country == Countries[i]) return (COUNTRY)i;
        return COUNTRY.NotSelected;
    }
    public ICollection<Order> Orders { get; set; }
    public ICollection<Reply> Reviews { get; set; }
    public string[] COUNTRIES => Item.Countries;

    public Item()
    {
        this.Country = COUNTRY.NotSelected;
        this.Name = string.Empty;
        this.FDescription = string.Empty;
        this.SDescription = string.Empty;
        this.Price = 0;
        this.Amount = 0;
        this.PhotoName = null;
        this.Available = false;
    }
    public Item GetCopy()
    {
        return new Item
        {
            Name = this.Name,
            Available = this.Available,
            SDescription = this.SDescription,
            FDescription = this.FDescription,
            Price = this.Price,
            Amount = this.Amount,
            Country = this.Country,
            PhotoName = this.PhotoName
        };
    }
    public void Equals(Item other)
    {
        this.Name = other.Name;
        this.Available = other.Available;
        this.SDescription = other.SDescription;
        this.FDescription = other.FDescription;
        this.Price= other.Price;
        this.Amount = other.Amount;
        this.Country = other.Country;
        this.PhotoName = other.PhotoName;
    }
}
