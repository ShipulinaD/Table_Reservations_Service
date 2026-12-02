using System;
using BookingService.Infrastructure.EntityFramework;
using BookingService.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace BookingService.Infrastructure.EntityFramework.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20260527154238_Initial")]
    partial class Initial
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.8")
                .HasAnnotation("Relational:MaxIdentifierLength", 63);

            NpgsqlModelBuilderExtensions.HasPostgresEnum(modelBuilder, "reservation_status", new[] { "pending", "reserved", "cancelled" });
            NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

            modelBuilder.Entity("BookingService.Domain.Admin", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("uuid")
                        .HasColumnName("id");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasColumnType("varchar")
                        .HasColumnName("name");

                    b.Property<string>("Phone")
                        .IsRequired()
                        .HasColumnType("varchar")
                        .HasColumnName("phone");

                    b.Property<Guid>("cafe_id")
                        .HasColumnType("uuid");

                    b.HasKey("Id");

                    b.HasIndex("cafe_id");

                    b.ToTable("admins", (string)null);
                });

            modelBuilder.Entity("BookingService.Domain.Cafe", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("uuid")
                        .HasColumnName("id");

                    b.Property<string>("Address")
                        .IsRequired()
                        .HasColumnType("varchar")
                        .HasColumnName("address");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasColumnType("varchar")
                        .HasColumnName("name");

                    b.HasKey("Id");

                    b.ToTable("cafes", (string)null);
                });

            modelBuilder.Entity("BookingService.Domain.Reservation", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("uuid")
                        .HasColumnName("id");

                    b.Property<int>("GuestsCount")
                        .HasColumnType("integer")
                        .HasColumnName("guests_count");

                    b.Property<ReservationStatus>("Status")
                        .HasColumnType("reservation_status")
                        .HasColumnName("status");

                    b.Property<Guid?>("confirmed_by")
                        .HasColumnType("uuid");

                    b.Property<Guid>("table_id")
                        .HasColumnType("uuid");

                    b.Property<Guid>("user_id")
                        .HasColumnType("uuid");

                    b.HasKey("Id");

                    b.HasIndex("confirmed_by");

                    b.HasIndex("table_id");

                    b.HasIndex("user_id");

                    b.ToTable("reservations", (string)null);
                });

            modelBuilder.Entity("BookingService.Domain.Table", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("uuid")
                        .HasColumnName("id");

                    b.Property<int>("Number")
                        .HasColumnType("integer")
                        .HasColumnName("number");

                    b.Property<int>("Seats")
                        .HasColumnType("integer")
                        .HasColumnName("seats");

                    b.Property<Guid>("cafe_id")
                        .HasColumnType("uuid");

                    b.HasKey("Id");

                    b.HasIndex("cafe_id");

                    b.ToTable("tables", (string)null);
                });

            modelBuilder.Entity("BookingService.Domain.User", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("uuid")
                        .HasColumnName("id");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasColumnType("varchar")
                        .HasColumnName("name");

                    b.Property<string>("Phone")
                        .IsRequired()
                        .HasColumnType("varchar")
                        .HasColumnName("phone");

                    b.HasKey("Id");

                    b.ToTable("users", (string)null);
                });

            modelBuilder.Entity("BookingService.Domain.Admin", b =>
                {
                    b.HasOne("BookingService.Domain.Cafe", "Cafe")
                        .WithMany()
                        .HasForeignKey("cafe_id")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Cafe");
                });

            modelBuilder.Entity("BookingService.Domain.Reservation", b =>
                {
                    b.HasOne("BookingService.Domain.Admin", "ConfirmedBy")
                        .WithMany()
                        .HasForeignKey("confirmed_by");

                    b.HasOne("BookingService.Domain.Table", "Table")
                        .WithMany("_reservations")
                        .HasForeignKey("table_id")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("BookingService.Domain.User", "User")
                        .WithMany("_reservations")
                        .HasForeignKey("user_id")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.OwnsOne("BookingService.ValueObjects.TimeRange", "TimeRange", b1 =>
                        {
                            b1.Property<Guid>("ReservationId")
                                .HasColumnType("uuid");

                            b1.Property<DateTime>("EndTime")
                                .HasColumnType("timestamp with time zone")
                                .HasColumnName("end_time");

                            b1.Property<DateTime>("StartTime")
                                .HasColumnType("timestamp with time zone")
                                .HasColumnName("start_time");

                            b1.HasKey("ReservationId");

                            b1.ToTable("reservations");

                            b1.WithOwner()
                                .HasForeignKey("ReservationId");
                        });

                    b.Navigation("ConfirmedBy");

                    b.Navigation("Table");

                    b.Navigation("TimeRange")
                        .IsRequired();

                    b.Navigation("User");
                });

            modelBuilder.Entity("BookingService.Domain.Table", b =>
                {
                    b.HasOne("BookingService.Domain.Cafe", "Cafe")
                        .WithMany("_tables")
                        .HasForeignKey("cafe_id")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Cafe");
                });

            modelBuilder.Entity("BookingService.Domain.Cafe", b =>
                {
                    b.Navigation("_tables");
                });

            modelBuilder.Entity("BookingService.Domain.Table", b =>
                {
                    b.Navigation("_reservations");
                });

            modelBuilder.Entity("BookingService.Domain.User", b =>
                {
                    b.Navigation("_reservations");
                });
#pragma warning restore 612, 618
        }
    }
}
