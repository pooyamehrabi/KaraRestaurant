using Application.Common.Services;
using AutoMapper.Features;
using Domain.Accounting.Entities;
using Domain.Common.EntitiesBase;
using Domain.Configuration.Entities;
using Domain.Inventory.Entities;
using Domain.Menu.Entities;
using Domain.Orders.Entities;
using Domain.Organizations.Entities;
using Domain.Security.Entities;
using Microsoft.EntityFrameworkCore;
using Restaurant.Infrastructure.Persistence.Configurations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        private readonly ICurrentUserService _currentUserService;
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<CardLog> CardLogs { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<Food> Foods { get; set; }
        public DbSet<FoodItem> FoodItems { get; set; }
        public DbSet<Function> Functions { get; set; }
        public DbSet<Remittance> Remittances { get; set; }
        public DbSet<RemittanceDetail> RemittanceDetails { get; set; }
        public DbSet<Receipt> Receipts { get; set; }
        public DbSet<ReceiptDetail> ReceiptDetails { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<Log> Logs { get; set; }
        public DbSet<MenuDaily> MenuDailies { get; set; }
        public DbSet<Term> Terms { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<OrderStatusLog> OrderStatusLogs { get; set; }
        public DbSet<Organization> Organizations { get; set; }
        public DbSet<PersonCalorieLimit> PersonCalorieLimits { get; set; }
        public DbSet<Person> People { get; set; }
        public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Domain.Organizations.Entities.Restaurant> Restaurants { get; set; }
        public DbSet<RestFood> RestFoods { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<RoleFunction> RoleFunctions { get; set; }
        public DbSet<Setting> Settings { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserFunction> UserFunctions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<CirclePattern> circlePatterns { get; set; }
        public DbSet<CirclePatternDetail> CirclePatternDetails { get; set; }
        public DbSet<DocumentType> DocumentTypes { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration<CardLog>(new CardLogConfiguration());
            modelBuilder.ApplyConfiguration<Category>(new CategoryConfiguration());
            modelBuilder.ApplyConfiguration<Device>(new DeviceConfiguration());
            modelBuilder.ApplyConfiguration<Feedback>(new FeedbackConfiguration());
            modelBuilder.ApplyConfiguration<Food>(new FoodConfiguration());
            modelBuilder.ApplyConfiguration<FoodItem>(new FoodItemConfiguration());
            modelBuilder.ApplyConfiguration<Function>(new  FunctionConfiguration());
            modelBuilder.ApplyConfiguration<Remittance>(new RemittanceConfiguration());
            modelBuilder.ApplyConfiguration<RemittanceDetail>(new RemittanceDetailConfiguration());
            modelBuilder.ApplyConfiguration<Receipt>(new ReceiptConfiguration());
            modelBuilder.ApplyConfiguration<ReceiptDetail>(new ReceiptDetailConfiguration());
            modelBuilder.ApplyConfiguration<Item>(new  ItemConfiguration());
            modelBuilder.ApplyConfiguration<Inventory>(new InventoryConfiguration());
            modelBuilder.ApplyConfiguration<Log>(new LogConfiguration());
            modelBuilder.ApplyConfiguration<MenuDaily>(new MenuDailyConfiguration());
            modelBuilder.ApplyConfiguration<Term>(new TermConfiguration());
            modelBuilder.ApplyConfiguration<Order>(new OrderConfiguration());
            modelBuilder.ApplyConfiguration<OrderDetail>(new OrderDetailConfiguration());
            modelBuilder.ApplyConfiguration<OrderStatusLog>(new OrderStatusLogConfiguration());
            modelBuilder.ApplyConfiguration<Organization>(new OrganizationConfiguration());
            modelBuilder.ApplyConfiguration<Person>(new PersonConfiguration());
            modelBuilder.ApplyConfiguration<PersonCalorieLimit>(new PersonCalorieLimitConfiguration());
            modelBuilder.ApplyConfiguration<PurchaseOrder>(new PurchaseOrderConfiguration());
            modelBuilder.ApplyConfiguration<Reservation>(new ReservationConfiguration());
            modelBuilder.ApplyConfiguration<Domain.Organizations.Entities.Restaurant>(new RestaurantConfiguration());
            modelBuilder.ApplyConfiguration<RestFood>(new RestFoodConfiguration());
            modelBuilder.ApplyConfiguration<Role>(new RoleConfiguration());
            modelBuilder.ApplyConfiguration<RoleFunction>(new RoleFunctionConfiguration());
            modelBuilder.ApplyConfiguration<Setting>(new SettingConfiguration());
            modelBuilder.ApplyConfiguration<Supplier>(new SupplierConfiguration());
            modelBuilder.ApplyConfiguration<Transaction>(new TransactionConfiguration());
            modelBuilder.ApplyConfiguration<User>(new UserConfiguration());
            modelBuilder.ApplyConfiguration<UserFunction>(new UserFunctionConfiguration());
            modelBuilder.ApplyConfiguration<UserRole>(new UserRoleConfiguration());
            modelBuilder.ApplyConfiguration< CirclePattern>(new  CirclePatternConfiguration());
            modelBuilder.ApplyConfiguration< CirclePatternDetail>(new  CirclePatternDetailConfiguration());
            modelBuilder.ApplyConfiguration<DocumentType>(new DocumentTypeConfiguration());
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                entity.SetTableName(entity.ClrType.Name);
            }
            base.OnModelCreating(modelBuilder);
        }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options,
                                     ICurrentUserService currentUserService)
            : base(options)
        {
            _currentUserService = currentUserService;
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var now = DateTime.Now;
            Guid userId = new Guid();
            try
            {
                userId = _currentUserService.UserId;
            }
            catch (Exception)
            {
                userId = new Guid("00000000-0000-0000-0000-000000000001");
            }

      

            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.Entity is BaseEntity auditable)
                {
                    switch (entry.State)
                    {
                        case EntityState.Added:
                            auditable.Created = now;
                            auditable.CreatedBy = userId;
                            break;

                        case EntityState.Modified:
                            auditable.LastModified = now;
                            auditable.LastModifiedBy = userId;
                            break;
                    }
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }

    }
}
