using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace demka27.Models;

public partial class VahitovaContext : DbContext
{
    public VahitovaContext()
    {
    }

    public VahitovaContext(DbContextOptions<VahitovaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Booking> Bookings { get; set; }

    public virtual DbSet<Equipment> Equipment { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Room> Rooms { get; set; }

    public virtual DbSet<RoomEquipment> RoomEquipments { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<StatusBooking> StatusBookings { get; set; }

    public virtual DbSet<TypeRoom> TypeRooms { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=192.168.2.18;Port=5432;Username=vahitova;Database=vahitova;Password=57643");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(e => e.BookingId).HasName("booking_pkey");

            entity.ToTable("booking", "demo2703");

            entity.Property(e => e.BookingId).HasColumnName("booking_id");
            entity.Property(e => e.DataCreate).HasColumnName("data_create");
            entity.Property(e => e.DateStart).HasColumnName("date_start");
            entity.Property(e => e.Duration).HasColumnName("duration");
            entity.Property(e => e.RoomId).HasColumnName("room_id");
            entity.Property(e => e.ServiceId).HasColumnName("service_id");
            entity.Property(e => e.StatusBookingId).HasColumnName("status_booking_id");
            entity.Property(e => e.TimeStart).HasColumnName("time_start");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Room).WithMany(p => p.Bookings)
                .HasForeignKey(d => d.RoomId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("booking_room_id_fkey");

            entity.HasOne(d => d.Service).WithMany(p => p.BookingServices)
                .HasForeignKey(d => d.ServiceId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("booking_service_id_fkey");

            entity.HasOne(d => d.StatusBooking).WithMany(p => p.BookingStatusBookings)
                .HasForeignKey(d => d.StatusBookingId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("booking_status_booking_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.Bookings)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("booking_user_id_fkey");
        });

        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(e => e.EquipmentId).HasName("equipment_pkey");

            entity.ToTable("equipment", "demo2703");

            entity.Property(e => e.EquipmentId).HasColumnName("equipment_id");
            entity.Property(e => e.EquipmentName)
                .HasColumnType("character varying")
                .HasColumnName("equipment_name");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("role_pkey");

            entity.ToTable("role", "demo2703");

            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.RoleName)
                .HasColumnType("character varying")
                .HasColumnName("role_name");
        });

        modelBuilder.Entity<Room>(entity =>
        {
            entity.HasKey(e => e.RoomId).HasName("room_pkey");

            entity.ToTable("room", "demo2703");

            entity.Property(e => e.RoomId).HasColumnName("room_id");
            entity.Property(e => e.Cost).HasColumnName("cost");
            entity.Property(e => e.Description)
                .HasColumnType("character varying")
                .HasColumnName("description");
            entity.Property(e => e.Discount).HasColumnName("discount");
            entity.Property(e => e.MinTime).HasColumnName("min_time");
            entity.Property(e => e.Photo)
                .HasColumnType("character varying")
                .HasColumnName("photo");
            entity.Property(e => e.Rating).HasColumnName("rating");
            entity.Property(e => e.RoomName)
                .HasColumnType("character varying")
                .HasColumnName("room_name");
            entity.Property(e => e.TypeRoomId).HasColumnName("type_room_id");
            entity.Property(e => e.Сapacity).HasColumnName("сapacity");

            entity.HasOne(d => d.TypeRoom).WithMany(p => p.Rooms)
                .HasForeignKey(d => d.TypeRoomId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("room_type_room_id_fkey");
        });

        modelBuilder.Entity<RoomEquipment>(entity =>
        {
            entity.HasKey(e => e.RoomEquipmentId).HasName("room_equipment_pkey");

            entity.ToTable("room_equipment", "demo2703");

            entity.Property(e => e.RoomEquipmentId).HasColumnName("room_equipment_id");
            entity.Property(e => e.EquipmentId).HasColumnName("equipment_id");
            entity.Property(e => e.RoomId).HasColumnName("room_id");

            entity.HasOne(d => d.Equipment).WithMany(p => p.RoomEquipments)
                .HasForeignKey(d => d.EquipmentId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("room_equipment_equipment_id_fkey");

            entity.HasOne(d => d.Room).WithMany(p => p.RoomEquipments)
                .HasForeignKey(d => d.RoomId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("room_equipment_room_id_fkey");
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.ServiceId).HasName("serice_pkey");

            entity.ToTable("service", "demo2703");

            entity.Property(e => e.ServiceId)
                .HasDefaultValueSql("nextval('demo2703.serice_service_id_seq'::regclass)")
                .HasColumnName("service_id");
            entity.Property(e => e.Cost).HasColumnName("cost");
            entity.Property(e => e.Description)
                .HasColumnType("character varying")
                .HasColumnName("description");
            entity.Property(e => e.ServiceName)
                .HasColumnType("character varying")
                .HasColumnName("service_name");
        });

        modelBuilder.Entity<StatusBooking>(entity =>
        {
            entity.HasKey(e => e.StatusBookingId).HasName("status_booking_pkey");

            entity.ToTable("status_booking", "demo2703");

            entity.Property(e => e.StatusBookingId).HasColumnName("status_booking_id");
            entity.Property(e => e.StatusBookingName)
                .HasColumnType("character varying")
                .HasColumnName("status_booking_name");
        });

        modelBuilder.Entity<TypeRoom>(entity =>
        {
            entity.HasKey(e => e.TypeRoomId).HasName("type_room_pkey");

            entity.ToTable("type_room", "demo2703");

            entity.Property(e => e.TypeRoomId).HasColumnName("type_room_id");
            entity.Property(e => e.TypeRoomName)
                .HasColumnType("character varying")
                .HasColumnName("type_room_name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("user_pkey");

            entity.ToTable("user", "demo2703");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Email)
                .HasColumnType("character varying")
                .HasColumnName("email");
            entity.Property(e => e.FullName)
                .HasColumnType("character varying")
                .HasColumnName("full_name");
            entity.Property(e => e.Password)
                .HasColumnType("character varying")
                .HasColumnName("password");
            entity.Property(e => e.Phone)
                .HasColumnType("character varying")
                .HasColumnName("phone");
            entity.Property(e => e.RoleId).HasColumnName("role_id");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("user_role_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
