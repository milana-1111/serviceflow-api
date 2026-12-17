using Microsoft.EntityFrameworkCore;
using ServiceFlow.Api.Models;

namespace ServiceFlow.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Master> Masters => Set<Master>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Service>()
    .Property(s => s.Price)
    .HasPrecision(10, 2);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Client)
            .WithMany(c => c.Appointments)
            .HasForeignKey(a => a.ClientId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Service)
            .WithMany(s => s.Appointments)
            .HasForeignKey(a => a.ServiceId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Master)
            .WithMany(m => m.Appointments)
            .HasForeignKey(a => a.MasterId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Client>().HasData(
            new Client { Id = 1, FullName = "Иван Петров", Phone = "+79000000001", Email = "ivan@mail.ru" },
            new Client { Id = 2, FullName = "Анна Смирнова", Phone = "+79000000002", Email = "anna@mail.ru" },
            new Client { Id = 3, FullName = "Сергей Кузнецов", Phone = "+79000000003", Email = "sergey@mail.ru" },
            new Client { Id = 4, FullName = "Мария Иванова", Phone = "+79000000004", Email = "maria@mail.ru" },
            new Client { Id = 5, FullName = "Дмитрий Соколов", Phone = "+79000000005", Email = "dmitry@mail.ru" }
        );

        modelBuilder.Entity<Service>().HasData(
            new Service { Id = 1, Title = "Мужская стрижка", DurationMinutes = 45, Price = 1500m },
            new Service { Id = 2, Title = "Женская стрижка", DurationMinutes = 90, Price = 3000m },
            new Service { Id = 3, Title = "Окрашивание", DurationMinutes = 120, Price = 5000m },
            new Service { Id = 4, Title = "Борода", DurationMinutes = 30, Price = 1000m },
            new Service { Id = 5, Title = "Укладка", DurationMinutes = 40, Price = 1200m }
        );

        modelBuilder.Entity<Master>().HasData(
            new Master { Id = 1, FullName = "Алексей Орлов", Specialization = "Барбер" },
            new Master { Id = 2, FullName = "Елена Волкова", Specialization = "Парикмахер-стилист" },
            new Master { Id = 3, FullName = "Никита Зайцев", Specialization = "Барбер" },
            new Master { Id = 4, FullName = "Ольга Морозова", Specialization = "Колорист" },
            new Master { Id = 5, FullName = "Павел Лебедев", Specialization = "Универсал" }
        );

        modelBuilder.Entity<Appointment>().HasData(
            new Appointment { Id = 1, ClientId = 1, ServiceId = 1, MasterId = 1, StartTime = new DateTime(2026, 12, 18, 10, 0, 0, DateTimeKind.Utc), Status = "Planned" },
            new Appointment { Id = 2, ClientId = 2, ServiceId = 2, MasterId = 2, StartTime = new DateTime(2026, 12, 18, 12, 0, 0, DateTimeKind.Utc), Status = "Planned" },
            new Appointment { Id = 3, ClientId = 3, ServiceId = 4, MasterId = 3, StartTime = new DateTime(2026, 12, 19, 14, 0, 0, DateTimeKind.Utc), Status = "Planned" },
            new Appointment { Id = 4, ClientId = 4, ServiceId = 3, MasterId = 4, StartTime = new DateTime(2026, 12, 19, 16, 0, 0, DateTimeKind.Utc), Status = "Planned" },
            new Appointment { Id = 5, ClientId = 5, ServiceId = 5, MasterId = 5, StartTime = new DateTime(2026, 12, 20, 11, 0, 0, DateTimeKind.Utc), Status = "Completed" }
        );
    }
}