using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Migrations
{
    /// <inheritdoc />
    public partial class m1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Beneficio",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Beneficio", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CargoAdicional",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Monto = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CargoAdicional", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CategoriaRepuesto",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriaRepuesto", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CategoriaRuta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriaRuta", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CondicionClimatica",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DescripcionClima = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CondicionClimatica", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CriterioCalificacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CriterioCalificacion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CuentaContable",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CuentaContable", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DepartamentoRH",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DepartamentoRH", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmpresaTransporte",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ContactoPrincipal = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EmailContacto = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TelefonoContacto = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FechaContrato = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EsActiva = table.Column<bool>(type: "bit", nullable: false),
                    UrlLogo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmpresaTransporte", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EntrenamientoConductor",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntrenamientoConductor", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EstadoContrato",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EsActiva = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadoContrato", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FabricanteVehiculo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FabricanteVehiculo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MapLayer",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreCapa = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Visibilidad = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MapLayer", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MetodoPago",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NombreMetodo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MetodoPago", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pais",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CodigoIso = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pais", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Permiso",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permiso", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PoliticaCancelacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PorcentajeReembolso = table.Column<decimal>(type: "decimal(5,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PoliticaCancelacion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProveedorMantenimiento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProveedorMantenimiento", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProveedorPago",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreProveedor = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProveedorPago", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Repuesto",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IdFabricante = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Repuesto", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RequisitoViaje",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Descripcion = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequisitoViaje", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rol",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreRol = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rol", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TareaMantenimiento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TareaMantenimiento", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoAusencia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoAusencia", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoCampus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoCampus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoCombustible",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoCombustible", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoContacto",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoContacto", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoContrato",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoContrato", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoDescuento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoDescuento", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoDocumentoRH",
                columns: table => new
                {
                    IdTipoDocumentoRh = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoDocumentoRH", x => x.IdTipoDocumentoRh);
                });

            migrationBuilder.CreateTable(
                name: "TipoEncuesta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoEncuesta", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoGeometria",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreTipo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoGeometria", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoIdentificacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoIdentificacion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoIncidente",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoIncidente", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoInspeccion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoInspeccion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoMantenimiento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoMantenimiento", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoParada",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoParada", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoPasajero",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoPasajero", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoResena",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoResena", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoTransaccion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoTransaccion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoUbicacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoUbicacion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoUsuario",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoUsuario", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoVehiculo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CapacidadMaxima = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoVehiculo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoViaje",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoViaje", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Universidad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Acronimo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DominioCorreo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EsVerificado = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Universidad", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ZonaGeografica",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ZonaGeografica", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ZonaTarifaria",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ZonaTarifaria", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ModeloVehiculo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IdFabricante = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModeloVehiculo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ModeloVehiculo_FabricanteVehiculo_IdFabricante",
                        column: x => x.IdFabricante,
                        principalTable: "FabricanteVehiculo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Ciudad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IdPais = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ciudad", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ciudad_Pais_IdPais",
                        column: x => x.IdPais,
                        principalTable: "Pais",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InventarioRepuesto",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRepuesto = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventarioRepuesto", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventarioRepuesto_Repuesto_IdRepuesto",
                        column: x => x.IdRepuesto,
                        principalTable: "Repuesto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RepuestoCategoria",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRepuesto = table.Column<int>(type: "int", nullable: false),
                    IdCategoria = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RepuestoCategoria", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RepuestoCategoria_CategoriaRepuesto_IdCategoria",
                        column: x => x.IdCategoria,
                        principalTable: "CategoriaRepuesto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RepuestoCategoria_Repuesto_IdRepuesto",
                        column: x => x.IdRepuesto,
                        principalTable: "Repuesto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RolPermiso",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRol = table.Column<int>(type: "int", nullable: false),
                    IdPermiso = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolPermiso", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RolPermiso_Permiso_IdPermiso",
                        column: x => x.IdPermiso,
                        principalTable: "Permiso",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolPermiso_Rol_IdRol",
                        column: x => x.IdRol,
                        principalTable: "Rol",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Descuento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IdTipoDescuento = table.Column<int>(type: "int", nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaFin = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Descuento", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Descuento_TipoDescuento_IdTipoDescuento",
                        column: x => x.IdTipoDescuento,
                        principalTable: "TipoDescuento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Encuesta",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EsActiva = table.Column<bool>(type: "bit", nullable: false),
                    IdTipoEncuesta = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Encuesta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Encuesta_TipoEncuesta_IdTipoEncuesta",
                        column: x => x.IdTipoEncuesta,
                        principalTable: "TipoEncuesta",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "GeoFeature",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdTipoGeometria = table.Column<int>(type: "int", maxLength: 10, nullable: false),
                    Geometria = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NombreFeature = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeoFeature", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GeoFeature_TipoGeometria_IdTipoGeometria",
                        column: x => x.IdTipoGeometria,
                        principalTable: "TipoGeometria",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ZonaGeometria",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreZona = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IdTipoGeometria = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ZonaGeometria", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ZonaGeometria_TipoGeometria_IdTipoGeometria",
                        column: x => x.IdTipoGeometria,
                        principalTable: "TipoGeometria",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Parada",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Latitud = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    Longitud = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    IdTipoParada = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parada", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Parada_TipoParada_IdTipoParada",
                        column: x => x.IdTipoParada,
                        principalTable: "TipoParada",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "HistorialPuntajePromedio",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntidadId = table.Column<int>(type: "int", nullable: false),
                    PuntajePromedio = table.Column<decimal>(type: "decimal(3,2)", nullable: false),
                    FechaCalculo = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialPuntajePromedio", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistorialPuntajePromedio_TipoResena_EntidadId",
                        column: x => x.EntidadId,
                        principalTable: "TipoResena",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Campus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IdUniversidad = table.Column<int>(type: "int", nullable: false),
                    IdTipoCampus = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Campus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Campus_TipoCampus_IdTipoCampus",
                        column: x => x.IdTipoCampus,
                        principalTable: "TipoCampus",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Campus_Universidad_IdUniversidad",
                        column: x => x.IdUniversidad,
                        principalTable: "Universidad",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CoordenadaZona",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdZonaGeometria = table.Column<int>(type: "int", nullable: false),
                    Latitud = table.Column<decimal>(type: "decimal(10,8)", nullable: false),
                    Longitud = table.Column<decimal>(type: "decimal(11,8)", nullable: false),
                    Orden = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoordenadaZona", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CoordenadaZona_ZonaGeografica_IdZonaGeometria",
                        column: x => x.IdZonaGeometria,
                        principalTable: "ZonaGeografica",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Ruta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    IdZonaTarifa = table.Column<int>(type: "int", nullable: true),
                    EsActiva = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ruta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ruta_ZonaTarifaria_IdZonaTarifa",
                        column: x => x.IdZonaTarifa,
                        principalTable: "ZonaTarifaria",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Tarifa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Monto = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IdZona = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tarifa", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tarifa_ZonaTarifaria_IdZona",
                        column: x => x.IdZona,
                        principalTable: "ZonaTarifaria",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Vehiculo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdModelo = table.Column<int>(type: "int", nullable: false),
                    Placa = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Kilometraje = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Año = table.Column<int>(type: "int", nullable: true),
                    IdTipoVehiculo = table.Column<int>(type: "int", nullable: true),
                    IdEmpresa = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehiculo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vehiculo_EmpresaTransporte_IdEmpresa",
                        column: x => x.IdEmpresa,
                        principalTable: "EmpresaTransporte",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Vehiculo_ModeloVehiculo_IdModelo",
                        column: x => x.IdModelo,
                        principalTable: "ModeloVehiculo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Vehiculo_TipoVehiculo_IdTipoVehiculo",
                        column: x => x.IdTipoVehiculo,
                        principalTable: "TipoVehiculo",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Provincia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IdCiudad = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Provincia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Provincia_Ciudad_IdCiudad",
                        column: x => x.IdCiudad,
                        principalTable: "Ciudad",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PreguntaEncuesta",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdEncuesta = table.Column<long>(type: "bigint", nullable: false),
                    TextoPregunta = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    TipoRespuesta = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    EsActiva = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreguntaEncuesta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PreguntaEncuesta_Encuesta_IdEncuesta",
                        column: x => x.IdEncuesta,
                        principalTable: "Encuesta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeatureProperty",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdFeature = table.Column<long>(type: "bigint", nullable: false),
                    Clave = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Valor = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeatureProperty", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeatureProperty_GeoFeature_IdFeature",
                        column: x => x.IdFeature,
                        principalTable: "GeoFeature",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LayerFeature",
                columns: table => new
                {
                    IdLayer = table.Column<int>(type: "int", nullable: false),
                    IdFeature = table.Column<long>(type: "bigint", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false),
                    Orden = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LayerFeature", x => new { x.IdLayer, x.IdFeature });
                    table.ForeignKey(
                        name: "FK_LayerFeature_GeoFeature_IdFeature",
                        column: x => x.IdFeature,
                        principalTable: "GeoFeature",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LayerFeature_MapLayer_IdLayer",
                        column: x => x.IdLayer,
                        principalTable: "MapLayer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Facultad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IdCampus = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Facultad", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Facultad_Campus_IdCampus",
                        column: x => x.IdCampus,
                        principalTable: "Campus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PuntoInteres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Latitud = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    Longitud = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    IdCampus = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PuntoInteres", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PuntoInteres_Campus_IdCampus",
                        column: x => x.IdCampus,
                        principalTable: "Campus",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DistanciaRuta",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRuta = table.Column<int>(type: "int", nullable: false),
                    DistanciaKm = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DistanciaRuta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DistanciaRuta_Ruta_IdRuta",
                        column: x => x.IdRuta,
                        principalTable: "Ruta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EventoTrafico",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRuta = table.Column<int>(type: "int", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Latitud = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    Longitud = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: true),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventoTrafico", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventoTrafico_Ruta_IdRuta",
                        column: x => x.IdRuta,
                        principalTable: "Ruta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HorarioEspecial",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRuta = table.Column<int>(type: "int", nullable: false),
                    FechaEspecial = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HoraSalida = table.Column<TimeSpan>(type: "time", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HorarioEspecial", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HorarioEspecial_Ruta_IdRuta",
                        column: x => x.IdRuta,
                        principalTable: "Ruta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HorarioRecurrente",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRuta = table.Column<int>(type: "int", nullable: false),
                    HoraSalida = table.Column<TimeSpan>(type: "time", nullable: false),
                    DiasSemana = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HorarioRecurrente", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HorarioRecurrente_Ruta_IdRuta",
                        column: x => x.IdRuta,
                        principalTable: "Ruta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RestriccionRuta",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRuta = table.Column<int>(type: "int", nullable: false),
                    TipoRestriccion = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FechaInicio = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaFin = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RestriccionRuta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RestriccionRuta_Ruta_IdRuta",
                        column: x => x.IdRuta,
                        principalTable: "Ruta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RutaCategoria",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRuta = table.Column<int>(type: "int", nullable: false),
                    IdCategoria = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RutaCategoria", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RutaCategoria_CategoriaRuta_IdCategoria",
                        column: x => x.IdCategoria,
                        principalTable: "CategoriaRuta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RutaCategoria_Ruta_IdRuta",
                        column: x => x.IdRuta,
                        principalTable: "Ruta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RutaParada",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRuta = table.Column<int>(type: "int", nullable: false),
                    IdParada = table.Column<int>(type: "int", nullable: false),
                    Orden = table.Column<int>(type: "int", nullable: false),
                    TiempoPromedioLlegada = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RutaParada", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RutaParada_Parada_IdParada",
                        column: x => x.IdParada,
                        principalTable: "Parada",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RutaParada_Ruta_IdRuta",
                        column: x => x.IdRuta,
                        principalTable: "Ruta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HistorialPrecioTarifa",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdTarifa = table.Column<int>(type: "int", nullable: false),
                    MontoAnterior = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MontoNuevo = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    FechaCambio = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialPrecioTarifa", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistorialPrecioTarifa_Tarifa_IdTarifa",
                        column: x => x.IdTarifa,
                        principalTable: "Tarifa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DesgasteComponente",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdVehiculo = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    KilometrajeDesgaste = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DesgasteComponente", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DesgasteComponente_Vehiculo_IdVehiculo",
                        column: x => x.IdVehiculo,
                        principalTable: "Vehiculo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DocumentoVehiculo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdVehiculo = table.Column<int>(type: "int", nullable: false),
                    TipoDocumento = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FechaExpiracion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentoVehiculo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DocumentoVehiculo_Vehiculo_IdVehiculo",
                        column: x => x.IdVehiculo,
                        principalTable: "Vehiculo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HistorialConsumoCombustible",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdVehiculo = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CantidadLitros = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    CostoTotal = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    KilometrajeRegistrado = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    IdTipoCombustible = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialConsumoCombustible", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistorialConsumoCombustible_TipoCombustible_IdTipoCombustible",
                        column: x => x.IdTipoCombustible,
                        principalTable: "TipoCombustible",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_HistorialConsumoCombustible_Vehiculo_IdVehiculo",
                        column: x => x.IdVehiculo,
                        principalTable: "Vehiculo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HistorialMantenimientoPreventivo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdVehiculo = table.Column<int>(type: "int", nullable: false),
                    FechaProgramada = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaRealizada = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Descripcion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialMantenimientoPreventivo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistorialMantenimientoPreventivo_Vehiculo_IdVehiculo",
                        column: x => x.IdVehiculo,
                        principalTable: "Vehiculo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LogInspeccion",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdVehiculo = table.Column<int>(type: "int", nullable: false),
                    FechaInspeccion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Resultados = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    EsAprobado = table.Column<bool>(type: "bit", nullable: true),
                    IdTipoInspeccion = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LogInspeccion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LogInspeccion_TipoInspeccion_IdTipoInspeccion",
                        column: x => x.IdTipoInspeccion,
                        principalTable: "TipoInspeccion",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LogInspeccion_Vehiculo_IdVehiculo",
                        column: x => x.IdVehiculo,
                        principalTable: "Vehiculo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrdenMantenimiento",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdVehiculo = table.Column<int>(type: "int", nullable: false),
                    IdTipoMantenimiento = table.Column<int>(type: "int", nullable: false),
                    IdProveedor = table.Column<int>(type: "int", nullable: true),
                    FechaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Costo = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Descripcion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenMantenimiento", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrdenMantenimiento_ProveedorMantenimiento_IdProveedor",
                        column: x => x.IdProveedor,
                        principalTable: "ProveedorMantenimiento",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_OrdenMantenimiento_TipoMantenimiento_IdTipoMantenimiento",
                        column: x => x.IdTipoMantenimiento,
                        principalTable: "TipoMantenimiento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrdenMantenimiento_Vehiculo_IdVehiculo",
                        column: x => x.IdVehiculo,
                        principalTable: "Vehiculo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Municipio",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IdProvincia = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Municipio", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Municipio_Provincia_IdProvincia",
                        column: x => x.IdProvincia,
                        principalTable: "Provincia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Carrera",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IdFacultad = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carrera", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Carrera_Facultad_IdFacultad",
                        column: x => x.IdFacultad,
                        principalTable: "Facultad",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ParadaPuntoInteres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdParada = table.Column<int>(type: "int", nullable: false),
                    IdPuntoInteres = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParadaPuntoInteres", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ParadaPuntoInteres_Parada_IdParada",
                        column: x => x.IdParada,
                        principalTable: "Parada",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ParadaPuntoInteres_PuntoInteres_IdPuntoInteres",
                        column: x => x.IdPuntoInteres,
                        principalTable: "PuntoInteres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AlertaTrafico",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdEvento = table.Column<long>(type: "bigint", nullable: false),
                    Mensaje = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlertaTrafico", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AlertaTrafico_EventoTrafico_IdEvento",
                        column: x => x.IdEvento,
                        principalTable: "EventoTrafico",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HorarioExcepcion",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdHorario = table.Column<int>(type: "int", nullable: false),
                    FechaExcepcion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HorarioExcepcion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HorarioExcepcion_HorarioRecurrente_IdHorario",
                        column: x => x.IdHorario,
                        principalTable: "HorarioRecurrente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrdenTarea",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdOrden = table.Column<long>(type: "bigint", nullable: false),
                    IdTarea = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenTarea", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrdenTarea_OrdenMantenimiento_IdOrden",
                        column: x => x.IdOrden,
                        principalTable: "OrdenMantenimiento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrdenTarea_TareaMantenimiento_IdTarea",
                        column: x => x.IdTarea,
                        principalTable: "TareaMantenimiento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RepuestoOrden",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdOrden = table.Column<long>(type: "bigint", nullable: false),
                    IdRepuesto = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RepuestoOrden", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RepuestoOrden_OrdenMantenimiento_IdOrden",
                        column: x => x.IdOrden,
                        principalTable: "OrdenMantenimiento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RepuestoOrden_Repuesto_IdRepuesto",
                        column: x => x.IdRepuesto,
                        principalTable: "Repuesto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Barrio",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IdMunicipio = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Barrio", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Barrio_Municipio_IdMunicipio",
                        column: x => x.IdMunicipio,
                        principalTable: "Municipio",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CoberturaZona",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdZonaGeografica = table.Column<int>(type: "int", nullable: false),
                    IdMunicipio = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    FechaEliminacion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoberturaZona", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CoberturaZona_Municipio_IdMunicipio",
                        column: x => x.IdMunicipio,
                        principalTable: "Municipio",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CoberturaZona_ZonaGeografica_IdZonaGeografica",
                        column: x => x.IdZonaGeografica,
                        principalTable: "ZonaGeografica",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PersonaSEGIP",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdTipoIdentificacion = table.Column<int>(type: "int", nullable: false),
                    NumeroIdentificacion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NombreCompleto = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Apellido = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FechaNacimiento = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LugarNacimiento = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonaSEGIP", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonaSEGIP_Municipio_LugarNacimiento",
                        column: x => x.LugarNacimiento,
                        principalTable: "Municipio",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PersonaSEGIP_TipoIdentificacion_IdTipoIdentificacion",
                        column: x => x.IdTipoIdentificacion,
                        principalTable: "TipoIdentificacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Curso",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Codigo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IdCarrera = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Curso", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Curso_Carrera_IdCarrera",
                        column: x => x.IdCarrera,
                        principalTable: "Carrera",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Calle",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IdBarrio = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Calle", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Calle_Barrio_IdBarrio",
                        column: x => x.IdBarrio,
                        principalTable: "Barrio",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContactoPersona",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdPersona = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdTipoContacto = table.Column<int>(type: "int", nullable: false),
                    Valor = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    EsVerificado = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactoPersona", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContactoPersona_PersonaSEGIP_IdPersona",
                        column: x => x.IdPersona,
                        principalTable: "PersonaSEGIP",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ContactoPersona_TipoContacto_IdTipoContacto",
                        column: x => x.IdTipoContacto,
                        principalTable: "TipoContacto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Usuario",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdPersona = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EsActivo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Usuario_PersonaSEGIP_IdPersona",
                        column: x => x.IdPersona,
                        principalTable: "PersonaSEGIP",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Ubicacion",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Latitud = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: false),
                    Longitud = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IdCalle = table.Column<long>(type: "bigint", nullable: true),
                    IdBarrio = table.Column<int>(type: "int", nullable: true),
                    IdTipoUbicacion = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ubicacion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ubicacion_Barrio_IdBarrio",
                        column: x => x.IdBarrio,
                        principalTable: "Barrio",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Ubicacion_Calle_IdCalle",
                        column: x => x.IdCalle,
                        principalTable: "Calle",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Ubicacion_TipoUbicacion_IdTipoUbicacion",
                        column: x => x.IdTipoUbicacion,
                        principalTable: "TipoUbicacion",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Autenticacion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContrasenaHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    UltimoAcceso = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IntentosFallidos = table.Column<int>(type: "int", nullable: false),
                    FechaBloqueo = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Autenticacion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Autenticacion_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Conductor",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Licencia = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FechaVencimientoLicencia = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IdEmpresa = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conductor", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Conductor_EmpresaTransporte_IdEmpresa",
                        column: x => x.IdEmpresa,
                        principalTable: "EmpresaTransporte",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Conductor_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Contrato",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdTipoContrato = table.Column<int>(type: "int", nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IdEstadoContrato = table.Column<int>(type: "int", nullable: false),
                    SalarioBase = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    IdDepartamentoRh = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contrato", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Contrato_DepartamentoRH_IdDepartamentoRh",
                        column: x => x.IdDepartamentoRh,
                        principalTable: "DepartamentoRH",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Contrato_EstadoContrato_IdEstadoContrato",
                        column: x => x.IdEstadoContrato,
                        principalTable: "EstadoContrato",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Contrato_TipoContrato_IdTipoContrato",
                        column: x => x.IdTipoContrato,
                        principalTable: "TipoContrato",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Contrato_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Docente",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NumeroEmpleado = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Docente", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Docente_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DocumentoEmpleado",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdTipoDocumento = table.Column<int>(type: "int", nullable: false),
                    UrlDocumento = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    NombreArchivo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Extension = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    TamanoBytes = table.Column<long>(type: "bigint", nullable: true),
                    FechaSubida = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentoEmpleado", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DocumentoEmpleado_TipoDocumentoRH_IdTipoDocumento",
                        column: x => x.IdTipoDocumento,
                        principalTable: "TipoDocumentoRH",
                        principalColumn: "IdTipoDocumentoRh",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DocumentoEmpleado_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Estudiante",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Matricula = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FechaIngreso = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estudiante", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Estudiante_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EvaluacionDesempeno",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FechaEvaluacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CalificacionGeneral = table.Column<int>(type: "int", nullable: true),
                    Comentarios = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvaluacionDesempeno", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EvaluacionDesempeno_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MetodoPagoUsuario",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdMetodoPago = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TokenPago = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MetodoPagoUsuario", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MetodoPagoUsuario_MetodoPago_IdMetodoPago",
                        column: x => x.IdMetodoPago,
                        principalTable: "MetodoPago",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MetodoPagoUsuario_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Perfil",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UrlFotoPerfil = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Biografia = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Perfil", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Perfil_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RegistroAsistencia",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HoraEntrada = table.Column<TimeSpan>(type: "time", nullable: true),
                    HoraSalida = table.Column<TimeSpan>(type: "time", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistroAsistencia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistroAsistencia_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Resena",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdTipoResena = table.Column<int>(type: "int", nullable: false),
                    ReferenciaId = table.Column<long>(type: "bigint", nullable: false),
                    CalificacionEstrellas = table.Column<int>(type: "int", nullable: false),
                    Comentario = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FechaResena = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resena", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Resena_TipoResena_IdTipoResena",
                        column: x => x.IdTipoResena,
                        principalTable: "TipoResena",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Resena_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RespuestaEncuesta",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdPregunta = table.Column<long>(type: "bigint", nullable: false),
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ValorRespuesta = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    FechaRespuesta = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RespuestaEncuesta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RespuestaEncuesta_PreguntaEncuesta_IdPregunta",
                        column: x => x.IdPregunta,
                        principalTable: "PreguntaEncuesta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RespuestaEncuesta_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SesionUsuario",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TokenSesion = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    IpDireccion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SesionUsuario", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SesionUsuario_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SuscripcionRuta",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdRuta = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SuscripcionRuta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SuscripcionRuta_Ruta_IdRuta",
                        column: x => x.IdRuta,
                        principalTable: "Ruta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SuscripcionRuta_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UsuarioRol",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdRol = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuarioRol", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsuarioRol_Rol_IdRol",
                        column: x => x.IdRol,
                        principalTable: "Rol",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UsuarioRol_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UsuarioTipo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IdTipoUsuario = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuarioTipo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsuarioTipo_TipoUsuario_IdTipoUsuario",
                        column: x => x.IdTipoUsuario,
                        principalTable: "TipoUsuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UsuarioTipo_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VacacionLicencia",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdTipoAusencia = table.Column<int>(type: "int", nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VacacionLicencia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VacacionLicencia_TipoAusencia_IdTipoAusencia",
                        column: x => x.IdTipoAusencia,
                        principalTable: "TipoAusencia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VacacionLicencia_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AsignacionConductorEntrenamiento",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdConductor = table.Column<long>(type: "bigint", nullable: false),
                    IdEntrenamiento = table.Column<int>(type: "int", nullable: false),
                    FechaFinalizacion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsignacionConductorEntrenamiento", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AsignacionConductorEntrenamiento_Conductor_IdConductor",
                        column: x => x.IdConductor,
                        principalTable: "Conductor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AsignacionConductorEntrenamiento_EntrenamientoConductor_IdEntrenamiento",
                        column: x => x.IdEntrenamiento,
                        principalTable: "EntrenamientoConductor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RegistroAccidente",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdVehiculo = table.Column<int>(type: "int", nullable: false),
                    IdConductor = table.Column<long>(type: "bigint", nullable: true),
                    FechaAccidente = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistroAccidente", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistroAccidente_Conductor_IdConductor",
                        column: x => x.IdConductor,
                        principalTable: "Conductor",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RegistroAccidente_Vehiculo_IdVehiculo",
                        column: x => x.IdVehiculo,
                        principalTable: "Vehiculo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Viaje",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdHorario = table.Column<int>(type: "int", nullable: true),
                    IdRuta = table.Column<int>(type: "int", nullable: false),
                    IdVehiculo = table.Column<int>(type: "int", nullable: false),
                    IdConductor = table.Column<long>(type: "bigint", nullable: true),
                    IdTipoViaje = table.Column<int>(type: "int", nullable: false),
                    FechaViaje = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HoraSalidaProgramada = table.Column<TimeSpan>(type: "time", nullable: false),
                    HoraSalidaReal = table.Column<TimeSpan>(type: "time", nullable: true),
                    HoraLlegadaReal = table.Column<TimeSpan>(type: "time", nullable: true),
                    EstadoViaje = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IdCondicionClimatica = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Viaje", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Viaje_CondicionClimatica_IdCondicionClimatica",
                        column: x => x.IdCondicionClimatica,
                        principalTable: "CondicionClimatica",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Viaje_Conductor_IdConductor",
                        column: x => x.IdConductor,
                        principalTable: "Conductor",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Viaje_HorarioRecurrente_IdHorario",
                        column: x => x.IdHorario,
                        principalTable: "HorarioRecurrente",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Viaje_Ruta_IdRuta",
                        column: x => x.IdRuta,
                        principalTable: "Ruta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Viaje_TipoViaje_IdTipoViaje",
                        column: x => x.IdTipoViaje,
                        principalTable: "TipoViaje",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Viaje_Vehiculo_IdVehiculo",
                        column: x => x.IdVehiculo,
                        principalTable: "Vehiculo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AsignacionBeneficio",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdContrato = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdBeneficio = table.Column<int>(type: "int", nullable: false),
                    FechaAsignacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    FechaEliminacion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsignacionBeneficio", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AsignacionBeneficio_Beneficio_IdBeneficio",
                        column: x => x.IdBeneficio,
                        principalTable: "Beneficio",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AsignacionBeneficio_Contrato_IdContrato",
                        column: x => x.IdContrato,
                        principalTable: "Contrato",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HistorialSalarial",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdContrato = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SalarioAnterior = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    SalarioNuevo = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    FechaCambio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialSalarial", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistorialSalarial_Contrato_IdContrato",
                        column: x => x.IdContrato,
                        principalTable: "Contrato",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AsignacionDocenteCurso",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCurso = table.Column<int>(type: "int", nullable: false),
                    IdDocente = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsignacionDocenteCurso", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AsignacionDocenteCurso_Curso_IdCurso",
                        column: x => x.IdCurso,
                        principalTable: "Curso",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AsignacionDocenteCurso_Docente_IdDocente",
                        column: x => x.IdDocente,
                        principalTable: "Docente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AsignacionEstudianteCarrera",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCarrera = table.Column<int>(type: "int", nullable: false),
                    IdEstudiante = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsignacionEstudianteCarrera", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AsignacionEstudianteCarrera_Carrera_IdCarrera",
                        column: x => x.IdCarrera,
                        principalTable: "Carrera",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AsignacionEstudianteCarrera_Estudiante_IdEstudiante",
                        column: x => x.IdEstudiante,
                        principalTable: "Estudiante",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CalificacionCriterio",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdResena = table.Column<long>(type: "bigint", nullable: false),
                    IdCriterio = table.Column<int>(type: "int", nullable: false),
                    CalificacionValor = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CalificacionCriterio", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CalificacionCriterio_CriterioCalificacion_IdCriterio",
                        column: x => x.IdCriterio,
                        principalTable: "CriterioCalificacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CalificacionCriterio_Resena_IdResena",
                        column: x => x.IdResena,
                        principalTable: "Resena",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LogModeracionResena",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdResena = table.Column<long>(type: "bigint", nullable: false),
                    IdUsuarioModerador = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Accion = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Razon = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FechaAccion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LogModeracionResena", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LogModeracionResena_Resena_IdResena",
                        column: x => x.IdResena,
                        principalTable: "Resena",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LogModeracionResena_Usuario_IdUsuarioModerador",
                        column: x => x.IdUsuarioModerador,
                        principalTable: "Usuario",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RespuestaResena",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdResena = table.Column<long>(type: "bigint", nullable: false),
                    IdUsuarioStaff = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ComentarioRespuesta = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    FechaRespuesta = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RespuestaResena", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RespuestaResena_Resena_IdResena",
                        column: x => x.IdResena,
                        principalTable: "Resena",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RespuestaResena_Usuario_IdUsuarioStaff",
                        column: x => x.IdUsuarioStaff,
                        principalTable: "Usuario",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AlertaSistema",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdViaje = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Mensaje = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EsLeida = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlertaSistema", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AlertaSistema_Viaje_IdViaje",
                        column: x => x.IdViaje,
                        principalTable: "Viaje",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AsientoViaje",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdViaje = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NumeroAsiento = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsientoViaje", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AsientoViaje_Viaje_IdViaje",
                        column: x => x.IdViaje,
                        principalTable: "Viaje",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AsignacionConductorVehiculo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdViaje = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdConductor = table.Column<long>(type: "bigint", nullable: false),
                    IdVehiculo = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    FechaEliminacion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsignacionConductorVehiculo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AsignacionConductorVehiculo_Conductor_IdConductor",
                        column: x => x.IdConductor,
                        principalTable: "Conductor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AsignacionConductorVehiculo_Vehiculo_IdVehiculo",
                        column: x => x.IdVehiculo,
                        principalTable: "Vehiculo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AsignacionConductorVehiculo_Viaje_IdViaje",
                        column: x => x.IdViaje,
                        principalTable: "Viaje",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IncidenteViaje",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdViaje = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdTipoIncidente = table.Column<int>(type: "int", nullable: true),
                    Descripcion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncidenteViaje", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IncidenteViaje_TipoIncidente_IdTipoIncidente",
                        column: x => x.IdTipoIncidente,
                        principalTable: "TipoIncidente",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_IncidenteViaje_Viaje_IdViaje",
                        column: x => x.IdViaje,
                        principalTable: "Viaje",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LogGPSViaje",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdViaje = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Latitud = table.Column<decimal>(type: "decimal(10,8)", nullable: false),
                    Longitud = table.Column<decimal>(type: "decimal(11,8)", nullable: false),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VelocidadKmh = table.Column<decimal>(type: "decimal(5,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LogGPSViaje", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LogGPSViaje_Viaje_IdViaje",
                        column: x => x.IdViaje,
                        principalTable: "Viaje",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ManifiestoViaje",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdViaje = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TotalPasajeros = table.Column<int>(type: "int", nullable: true),
                    TotalRecaudacion = table.Column<decimal>(type: "decimal(10,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ManifiestoViaje", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ManifiestoViaje_Viaje_IdViaje",
                        column: x => x.IdViaje,
                        principalTable: "Viaje",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ParadaRealizadaViaje",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdViaje = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdParada = table.Column<int>(type: "int", nullable: false),
                    HoraLlegadaReal = table.Column<TimeSpan>(type: "time", nullable: true),
                    HoraSalidaReal = table.Column<TimeSpan>(type: "time", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParadaRealizadaViaje", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ParadaRealizadaViaje_Parada_IdParada",
                        column: x => x.IdParada,
                        principalTable: "Parada",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ParadaRealizadaViaje_Viaje_IdViaje",
                        column: x => x.IdViaje,
                        principalTable: "Viaje",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PasajeroViaje",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdViaje = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdTipoPasajero = table.Column<int>(type: "int", nullable: true),
                    IdParadaAbordaje = table.Column<int>(type: "int", nullable: false),
                    IdPuntoDescenso = table.Column<int>(type: "int", nullable: true),
                    FechaAbordaje = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaDesenco = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PasajeroViaje", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PasajeroViaje_Parada_IdParadaAbordaje",
                        column: x => x.IdParadaAbordaje,
                        principalTable: "Parada",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PasajeroViaje_Parada_IdPuntoDescenso",
                        column: x => x.IdPuntoDescenso,
                        principalTable: "Parada",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PasajeroViaje_TipoPasajero_IdTipoPasajero",
                        column: x => x.IdTipoPasajero,
                        principalTable: "TipoPasajero",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PasajeroViaje_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PasajeroViaje_Viaje_IdViaje",
                        column: x => x.IdViaje,
                        principalTable: "Viaje",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ViajeRequisito",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdViaje = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdRequisito = table.Column<int>(type: "int", nullable: false),
                    EstadoCumplimiento = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ViajeRequisito", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ViajeRequisito_RequisitoViaje_IdRequisito",
                        column: x => x.IdRequisito,
                        principalTable: "RequisitoViaje",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ViajeRequisito_Viaje_IdViaje",
                        column: x => x.IdViaje,
                        principalTable: "Viaje",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ViajeReservadoHistorial",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdViaje = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FechaReserva = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EstadoReserva = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ViajeReservadoHistorial", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ViajeReservadoHistorial_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ViajeReservadoHistorial_Viaje_IdViaje",
                        column: x => x.IdViaje,
                        principalTable: "Viaje",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reserva",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdUsuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdAsiento = table.Column<long>(type: "bigint", nullable: false),
                    MontoTotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    FechaReserva = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IdPoliticaCancelacion = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reserva", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reserva_AsientoViaje_IdAsiento",
                        column: x => x.IdAsiento,
                        principalTable: "AsientoViaje",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reserva_PoliticaCancelacion_IdPoliticaCancelacion",
                        column: x => x.IdPoliticaCancelacion,
                        principalTable: "PoliticaCancelacion",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Reserva_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EventoParada",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdParadaViaje = table.Column<long>(type: "bigint", nullable: false),
                    TipoEvento = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventoParada", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventoParada_ParadaRealizadaViaje_IdParadaViaje",
                        column: x => x.IdParadaViaje,
                        principalTable: "ParadaRealizadaViaje",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SeguimientoPasajero",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdPasajeroViaje = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FechaAbordaje = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaDescenso = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeguimientoPasajero", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SeguimientoPasajero_PasajeroViaje_IdPasajeroViaje",
                        column: x => x.IdPasajeroViaje,
                        principalTable: "PasajeroViaje",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CargoAplicado",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdReserva = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdCargo = table.Column<long>(type: "bigint", nullable: false),
                    MontoCargo = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CargoAplicado", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CargoAplicado_CargoAdicional_IdCargo",
                        column: x => x.IdCargo,
                        principalTable: "CargoAdicional",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CargoAplicado_Reserva_IdReserva",
                        column: x => x.IdReserva,
                        principalTable: "Reserva",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DescuentoAplicado",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdReserva = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdDescuento = table.Column<int>(type: "int", nullable: false),
                    MontoDescuento = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DescuentoAplicado", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DescuentoAplicado_Descuento_IdDescuento",
                        column: x => x.IdDescuento,
                        principalTable: "Descuento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DescuentoAplicado_Reserva_IdReserva",
                        column: x => x.IdReserva,
                        principalTable: "Reserva",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReservaHistorialEstado",
                columns: table => new
                {
                    IdHistorial = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdReserva = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EstadoAnterior = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EstadoNuevo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FechaCambio = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReservaHistorialEstado", x => x.IdHistorial);
                    table.ForeignKey(
                        name: "FK_ReservaHistorialEstado_Reserva_IdReserva",
                        column: x => x.IdReserva,
                        principalTable: "Reserva",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TransaccionPago",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdReserva = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdProveedorPago = table.Column<int>(type: "int", nullable: true),
                    MontoTransaccion = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    EstadoTransaccion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaTransaccion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdMetodoPago = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransaccionPago", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransaccionPago_MetodoPago_IdMetodoPago",
                        column: x => x.IdMetodoPago,
                        principalTable: "MetodoPago",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TransaccionPago_ProveedorPago_IdProveedorPago",
                        column: x => x.IdProveedorPago,
                        principalTable: "ProveedorPago",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TransaccionPago_Reserva_IdReserva",
                        column: x => x.IdReserva,
                        principalTable: "Reserva",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reembolso",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdTransaccion = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MontoReembolso = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    EstadoReembolso = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FechaReembolso = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reembolso", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reembolso_TransaccionPago_IdTransaccion",
                        column: x => x.IdTransaccion,
                        principalTable: "TransaccionPago",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RegistroFinanciero",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdTransaccion = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IdReserva = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IdCuentaContable = table.Column<int>(type: "int", nullable: true),
                    Monto = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdTipoTransaccion = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistroFinanciero", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistroFinanciero_CuentaContable_IdCuentaContable",
                        column: x => x.IdCuentaContable,
                        principalTable: "CuentaContable",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RegistroFinanciero_Reserva_IdReserva",
                        column: x => x.IdReserva,
                        principalTable: "Reserva",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RegistroFinanciero_TipoTransaccion_IdTipoTransaccion",
                        column: x => x.IdTipoTransaccion,
                        principalTable: "TipoTransaccion",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RegistroFinanciero_TransaccionPago_IdTransaccion",
                        column: x => x.IdTransaccion,
                        principalTable: "TransaccionPago",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AlertaSistema_IdViaje",
                table: "AlertaSistema",
                column: "IdViaje");

            migrationBuilder.CreateIndex(
                name: "IX_AlertaTrafico_IdEvento",
                table: "AlertaTrafico",
                column: "IdEvento");

            migrationBuilder.CreateIndex(
                name: "IX_AsientoViaje_IdViaje",
                table: "AsientoViaje",
                column: "IdViaje");

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionBeneficio_IdBeneficio",
                table: "AsignacionBeneficio",
                column: "IdBeneficio");

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionBeneficio_IdContrato",
                table: "AsignacionBeneficio",
                column: "IdContrato");

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionConductorEntrenamiento_IdConductor",
                table: "AsignacionConductorEntrenamiento",
                column: "IdConductor");

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionConductorEntrenamiento_IdEntrenamiento",
                table: "AsignacionConductorEntrenamiento",
                column: "IdEntrenamiento");

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionConductorVehiculo_IdConductor",
                table: "AsignacionConductorVehiculo",
                column: "IdConductor");

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionConductorVehiculo_IdVehiculo",
                table: "AsignacionConductorVehiculo",
                column: "IdVehiculo");

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionConductorVehiculo_IdViaje",
                table: "AsignacionConductorVehiculo",
                column: "IdViaje");

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionDocenteCurso_IdCurso",
                table: "AsignacionDocenteCurso",
                column: "IdCurso");

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionDocenteCurso_IdDocente",
                table: "AsignacionDocenteCurso",
                column: "IdDocente");

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionEstudianteCarrera_IdCarrera",
                table: "AsignacionEstudianteCarrera",
                column: "IdCarrera");

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionEstudianteCarrera_IdEstudiante",
                table: "AsignacionEstudianteCarrera",
                column: "IdEstudiante");

            migrationBuilder.CreateIndex(
                name: "IX_Autenticacion_IdUsuario",
                table: "Autenticacion",
                column: "IdUsuario",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Barrio_IdMunicipio",
                table: "Barrio",
                column: "IdMunicipio");

            migrationBuilder.CreateIndex(
                name: "IX_Beneficio_Nombre",
                table: "Beneficio",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CalificacionCriterio_IdCriterio",
                table: "CalificacionCriterio",
                column: "IdCriterio");

            migrationBuilder.CreateIndex(
                name: "IX_CalificacionCriterio_IdResena",
                table: "CalificacionCriterio",
                column: "IdResena");

            migrationBuilder.CreateIndex(
                name: "IX_Calle_IdBarrio",
                table: "Calle",
                column: "IdBarrio");

            migrationBuilder.CreateIndex(
                name: "IX_Campus_IdTipoCampus",
                table: "Campus",
                column: "IdTipoCampus");

            migrationBuilder.CreateIndex(
                name: "IX_Campus_IdUniversidad",
                table: "Campus",
                column: "IdUniversidad");

            migrationBuilder.CreateIndex(
                name: "IX_CargoAdicional_Nombre",
                table: "CargoAdicional",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CargoAplicado_IdCargo",
                table: "CargoAplicado",
                column: "IdCargo");

            migrationBuilder.CreateIndex(
                name: "IX_CargoAplicado_IdReserva",
                table: "CargoAplicado",
                column: "IdReserva");

            migrationBuilder.CreateIndex(
                name: "IX_Carrera_IdFacultad",
                table: "Carrera",
                column: "IdFacultad");

            migrationBuilder.CreateIndex(
                name: "IX_Ciudad_IdPais",
                table: "Ciudad",
                column: "IdPais");

            migrationBuilder.CreateIndex(
                name: "IX_CoberturaZona_IdMunicipio",
                table: "CoberturaZona",
                column: "IdMunicipio");

            migrationBuilder.CreateIndex(
                name: "IX_CoberturaZona_IdZonaGeografica",
                table: "CoberturaZona",
                column: "IdZonaGeografica");

            migrationBuilder.CreateIndex(
                name: "IX_Conductor_IdEmpresa",
                table: "Conductor",
                column: "IdEmpresa");

            migrationBuilder.CreateIndex(
                name: "IX_Conductor_IdUsuario",
                table: "Conductor",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_ContactoPersona_IdPersona",
                table: "ContactoPersona",
                column: "IdPersona");

            migrationBuilder.CreateIndex(
                name: "IX_ContactoPersona_IdTipoContacto",
                table: "ContactoPersona",
                column: "IdTipoContacto");

            migrationBuilder.CreateIndex(
                name: "IX_Contrato_IdDepartamentoRh",
                table: "Contrato",
                column: "IdDepartamentoRh");

            migrationBuilder.CreateIndex(
                name: "IX_Contrato_IdEstadoContrato",
                table: "Contrato",
                column: "IdEstadoContrato");

            migrationBuilder.CreateIndex(
                name: "IX_Contrato_IdTipoContrato",
                table: "Contrato",
                column: "IdTipoContrato");

            migrationBuilder.CreateIndex(
                name: "IX_Contrato_IdUsuario",
                table: "Contrato",
                column: "IdUsuario",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CoordenadaZona_IdZonaGeometria",
                table: "CoordenadaZona",
                column: "IdZonaGeometria");

            migrationBuilder.CreateIndex(
                name: "IX_CriterioCalificacion_Nombre",
                table: "CriterioCalificacion",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CuentaContable_Nombre",
                table: "CuentaContable",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Curso_IdCarrera",
                table: "Curso",
                column: "IdCarrera");

            migrationBuilder.CreateIndex(
                name: "IX_DepartamentoRH_Nombre",
                table: "DepartamentoRH",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Descuento_IdTipoDescuento",
                table: "Descuento",
                column: "IdTipoDescuento");

            migrationBuilder.CreateIndex(
                name: "IX_DescuentoAplicado_IdDescuento",
                table: "DescuentoAplicado",
                column: "IdDescuento");

            migrationBuilder.CreateIndex(
                name: "IX_DescuentoAplicado_IdReserva",
                table: "DescuentoAplicado",
                column: "IdReserva");

            migrationBuilder.CreateIndex(
                name: "IX_DesgasteComponente_IdVehiculo",
                table: "DesgasteComponente",
                column: "IdVehiculo");

            migrationBuilder.CreateIndex(
                name: "IX_DistanciaRuta_IdRuta",
                table: "DistanciaRuta",
                column: "IdRuta");

            migrationBuilder.CreateIndex(
                name: "IX_Docente_IdUsuario",
                table: "Docente",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentoEmpleado_IdTipoDocumento",
                table: "DocumentoEmpleado",
                column: "IdTipoDocumento");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentoEmpleado_IdUsuario",
                table: "DocumentoEmpleado",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentoVehiculo_IdVehiculo",
                table: "DocumentoVehiculo",
                column: "IdVehiculo");

            migrationBuilder.CreateIndex(
                name: "IX_Encuesta_IdTipoEncuesta",
                table: "Encuesta",
                column: "IdTipoEncuesta");

            migrationBuilder.CreateIndex(
                name: "IX_Estudiante_IdUsuario",
                table: "Estudiante",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_EvaluacionDesempeno_IdUsuario",
                table: "EvaluacionDesempeno",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_EventoParada_IdParadaViaje",
                table: "EventoParada",
                column: "IdParadaViaje");

            migrationBuilder.CreateIndex(
                name: "IX_EventoTrafico_IdRuta",
                table: "EventoTrafico",
                column: "IdRuta");

            migrationBuilder.CreateIndex(
                name: "IX_Facultad_IdCampus",
                table: "Facultad",
                column: "IdCampus");

            migrationBuilder.CreateIndex(
                name: "IX_FeatureProperty_IdFeature",
                table: "FeatureProperty",
                column: "IdFeature");

            migrationBuilder.CreateIndex(
                name: "IX_GeoFeature_IdTipoGeometria",
                table: "GeoFeature",
                column: "IdTipoGeometria");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialConsumoCombustible_IdTipoCombustible",
                table: "HistorialConsumoCombustible",
                column: "IdTipoCombustible");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialConsumoCombustible_IdVehiculo",
                table: "HistorialConsumoCombustible",
                column: "IdVehiculo");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialMantenimientoPreventivo_IdVehiculo",
                table: "HistorialMantenimientoPreventivo",
                column: "IdVehiculo");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialPrecioTarifa_IdTarifa",
                table: "HistorialPrecioTarifa",
                column: "IdTarifa");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialPuntajePromedio_EntidadId",
                table: "HistorialPuntajePromedio",
                column: "EntidadId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialSalarial_IdContrato",
                table: "HistorialSalarial",
                column: "IdContrato");

            migrationBuilder.CreateIndex(
                name: "IX_HorarioEspecial_IdRuta",
                table: "HorarioEspecial",
                column: "IdRuta");

            migrationBuilder.CreateIndex(
                name: "IX_HorarioExcepcion_IdHorario",
                table: "HorarioExcepcion",
                column: "IdHorario");

            migrationBuilder.CreateIndex(
                name: "IX_HorarioRecurrente_IdRuta",
                table: "HorarioRecurrente",
                column: "IdRuta");

            migrationBuilder.CreateIndex(
                name: "IX_IncidenteViaje_IdTipoIncidente",
                table: "IncidenteViaje",
                column: "IdTipoIncidente");

            migrationBuilder.CreateIndex(
                name: "IX_IncidenteViaje_IdViaje",
                table: "IncidenteViaje",
                column: "IdViaje");

            migrationBuilder.CreateIndex(
                name: "IX_InventarioRepuesto_IdRepuesto",
                table: "InventarioRepuesto",
                column: "IdRepuesto");

            migrationBuilder.CreateIndex(
                name: "IX_LayerFeature_IdFeature",
                table: "LayerFeature",
                column: "IdFeature");

            migrationBuilder.CreateIndex(
                name: "IX_LogGPSViaje_IdViaje",
                table: "LogGPSViaje",
                column: "IdViaje");

            migrationBuilder.CreateIndex(
                name: "IX_LogInspeccion_IdTipoInspeccion",
                table: "LogInspeccion",
                column: "IdTipoInspeccion");

            migrationBuilder.CreateIndex(
                name: "IX_LogInspeccion_IdVehiculo",
                table: "LogInspeccion",
                column: "IdVehiculo");

            migrationBuilder.CreateIndex(
                name: "IX_LogModeracionResena_IdResena",
                table: "LogModeracionResena",
                column: "IdResena");

            migrationBuilder.CreateIndex(
                name: "IX_LogModeracionResena_IdUsuarioModerador",
                table: "LogModeracionResena",
                column: "IdUsuarioModerador");

            migrationBuilder.CreateIndex(
                name: "IX_ManifiestoViaje_IdViaje",
                table: "ManifiestoViaje",
                column: "IdViaje");

            migrationBuilder.CreateIndex(
                name: "IX_MapLayer_NombreCapa",
                table: "MapLayer",
                column: "NombreCapa",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MetodoPagoUsuario_IdMetodoPago",
                table: "MetodoPagoUsuario",
                column: "IdMetodoPago");

            migrationBuilder.CreateIndex(
                name: "IX_MetodoPagoUsuario_IdUsuario",
                table: "MetodoPagoUsuario",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_ModeloVehiculo_IdFabricante",
                table: "ModeloVehiculo",
                column: "IdFabricante");

            migrationBuilder.CreateIndex(
                name: "IX_Municipio_IdProvincia",
                table: "Municipio",
                column: "IdProvincia");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenMantenimiento_IdProveedor",
                table: "OrdenMantenimiento",
                column: "IdProveedor");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenMantenimiento_IdTipoMantenimiento",
                table: "OrdenMantenimiento",
                column: "IdTipoMantenimiento");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenMantenimiento_IdVehiculo",
                table: "OrdenMantenimiento",
                column: "IdVehiculo");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenTarea_IdOrden",
                table: "OrdenTarea",
                column: "IdOrden");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenTarea_IdTarea",
                table: "OrdenTarea",
                column: "IdTarea");

            migrationBuilder.CreateIndex(
                name: "IX_Parada_IdTipoParada",
                table: "Parada",
                column: "IdTipoParada");

            migrationBuilder.CreateIndex(
                name: "IX_ParadaPuntoInteres_IdParada",
                table: "ParadaPuntoInteres",
                column: "IdParada");

            migrationBuilder.CreateIndex(
                name: "IX_ParadaPuntoInteres_IdPuntoInteres",
                table: "ParadaPuntoInteres",
                column: "IdPuntoInteres");

            migrationBuilder.CreateIndex(
                name: "IX_ParadaRealizadaViaje_IdParada",
                table: "ParadaRealizadaViaje",
                column: "IdParada");

            migrationBuilder.CreateIndex(
                name: "IX_ParadaRealizadaViaje_IdViaje",
                table: "ParadaRealizadaViaje",
                column: "IdViaje");

            migrationBuilder.CreateIndex(
                name: "IX_PasajeroViaje_IdParadaAbordaje",
                table: "PasajeroViaje",
                column: "IdParadaAbordaje");

            migrationBuilder.CreateIndex(
                name: "IX_PasajeroViaje_IdPuntoDescenso",
                table: "PasajeroViaje",
                column: "IdPuntoDescenso");

            migrationBuilder.CreateIndex(
                name: "IX_PasajeroViaje_IdTipoPasajero",
                table: "PasajeroViaje",
                column: "IdTipoPasajero");

            migrationBuilder.CreateIndex(
                name: "IX_PasajeroViaje_IdUsuario",
                table: "PasajeroViaje",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_PasajeroViaje_IdViaje",
                table: "PasajeroViaje",
                column: "IdViaje");

            migrationBuilder.CreateIndex(
                name: "IX_Perfil_IdUsuario",
                table: "Perfil",
                column: "IdUsuario",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PersonaSEGIP_IdTipoIdentificacion",
                table: "PersonaSEGIP",
                column: "IdTipoIdentificacion");

            migrationBuilder.CreateIndex(
                name: "IX_PersonaSEGIP_LugarNacimiento",
                table: "PersonaSEGIP",
                column: "LugarNacimiento");

            migrationBuilder.CreateIndex(
                name: "IX_PoliticaCancelacion_Nombre",
                table: "PoliticaCancelacion",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PreguntaEncuesta_IdEncuesta",
                table: "PreguntaEncuesta",
                column: "IdEncuesta");

            migrationBuilder.CreateIndex(
                name: "IX_Provincia_IdCiudad",
                table: "Provincia",
                column: "IdCiudad");

            migrationBuilder.CreateIndex(
                name: "IX_PuntoInteres_IdCampus",
                table: "PuntoInteres",
                column: "IdCampus");

            migrationBuilder.CreateIndex(
                name: "IX_Reembolso_IdTransaccion",
                table: "Reembolso",
                column: "IdTransaccion");

            migrationBuilder.CreateIndex(
                name: "IX_RegistroAccidente_IdConductor",
                table: "RegistroAccidente",
                column: "IdConductor");

            migrationBuilder.CreateIndex(
                name: "IX_RegistroAccidente_IdVehiculo",
                table: "RegistroAccidente",
                column: "IdVehiculo");

            migrationBuilder.CreateIndex(
                name: "IX_RegistroAsistencia_IdUsuario",
                table: "RegistroAsistencia",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_RegistroFinanciero_IdCuentaContable",
                table: "RegistroFinanciero",
                column: "IdCuentaContable");

            migrationBuilder.CreateIndex(
                name: "IX_RegistroFinanciero_IdReserva",
                table: "RegistroFinanciero",
                column: "IdReserva");

            migrationBuilder.CreateIndex(
                name: "IX_RegistroFinanciero_IdTipoTransaccion",
                table: "RegistroFinanciero",
                column: "IdTipoTransaccion");

            migrationBuilder.CreateIndex(
                name: "IX_RegistroFinanciero_IdTransaccion",
                table: "RegistroFinanciero",
                column: "IdTransaccion");

            migrationBuilder.CreateIndex(
                name: "IX_RepuestoCategoria_IdCategoria",
                table: "RepuestoCategoria",
                column: "IdCategoria");

            migrationBuilder.CreateIndex(
                name: "IX_RepuestoCategoria_IdRepuesto",
                table: "RepuestoCategoria",
                column: "IdRepuesto");

            migrationBuilder.CreateIndex(
                name: "IX_RepuestoOrden_IdOrden",
                table: "RepuestoOrden",
                column: "IdOrden");

            migrationBuilder.CreateIndex(
                name: "IX_RepuestoOrden_IdRepuesto",
                table: "RepuestoOrden",
                column: "IdRepuesto");

            migrationBuilder.CreateIndex(
                name: "IX_Resena_IdTipoResena",
                table: "Resena",
                column: "IdTipoResena");

            migrationBuilder.CreateIndex(
                name: "IX_Resena_IdUsuario",
                table: "Resena",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_Reserva_IdAsiento",
                table: "Reserva",
                column: "IdAsiento");

            migrationBuilder.CreateIndex(
                name: "IX_Reserva_IdPoliticaCancelacion",
                table: "Reserva",
                column: "IdPoliticaCancelacion");

            migrationBuilder.CreateIndex(
                name: "IX_Reserva_IdUsuario",
                table: "Reserva",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_ReservaHistorialEstado_IdReserva",
                table: "ReservaHistorialEstado",
                column: "IdReserva");

            migrationBuilder.CreateIndex(
                name: "IX_RespuestaEncuesta_IdPregunta",
                table: "RespuestaEncuesta",
                column: "IdPregunta");

            migrationBuilder.CreateIndex(
                name: "IX_RespuestaEncuesta_IdUsuario",
                table: "RespuestaEncuesta",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_RespuestaResena_IdResena",
                table: "RespuestaResena",
                column: "IdResena");

            migrationBuilder.CreateIndex(
                name: "IX_RespuestaResena_IdUsuarioStaff",
                table: "RespuestaResena",
                column: "IdUsuarioStaff");

            migrationBuilder.CreateIndex(
                name: "IX_RestriccionRuta_IdRuta",
                table: "RestriccionRuta",
                column: "IdRuta");

            migrationBuilder.CreateIndex(
                name: "IX_RolPermiso_IdPermiso",
                table: "RolPermiso",
                column: "IdPermiso");

            migrationBuilder.CreateIndex(
                name: "IX_RolPermiso_IdRol",
                table: "RolPermiso",
                column: "IdRol");

            migrationBuilder.CreateIndex(
                name: "IX_Ruta_IdZonaTarifa",
                table: "Ruta",
                column: "IdZonaTarifa");

            migrationBuilder.CreateIndex(
                name: "IX_RutaCategoria_IdCategoria",
                table: "RutaCategoria",
                column: "IdCategoria");

            migrationBuilder.CreateIndex(
                name: "IX_RutaCategoria_IdRuta",
                table: "RutaCategoria",
                column: "IdRuta");

            migrationBuilder.CreateIndex(
                name: "IX_RutaParada_IdParada",
                table: "RutaParada",
                column: "IdParada");

            migrationBuilder.CreateIndex(
                name: "IX_RutaParada_IdRuta",
                table: "RutaParada",
                column: "IdRuta");

            migrationBuilder.CreateIndex(
                name: "IX_SeguimientoPasajero_IdPasajeroViaje",
                table: "SeguimientoPasajero",
                column: "IdPasajeroViaje");

            migrationBuilder.CreateIndex(
                name: "IX_SesionUsuario_IdUsuario",
                table: "SesionUsuario",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_SuscripcionRuta_IdRuta",
                table: "SuscripcionRuta",
                column: "IdRuta");

            migrationBuilder.CreateIndex(
                name: "IX_SuscripcionRuta_IdUsuario",
                table: "SuscripcionRuta",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_Tarifa_IdZona",
                table: "Tarifa",
                column: "IdZona");

            migrationBuilder.CreateIndex(
                name: "IX_Tarifa_Nombre",
                table: "Tarifa",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TipoAusencia_Nombre",
                table: "TipoAusencia",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TipoDescuento_Nombre",
                table: "TipoDescuento",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TipoDocumentoRH_Nombre",
                table: "TipoDocumentoRH",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TipoEncuesta_Nombre",
                table: "TipoEncuesta",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TipoGeometria_NombreTipo",
                table: "TipoGeometria",
                column: "NombreTipo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TipoResena_Nombre",
                table: "TipoResena",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TipoTransaccion_Nombre",
                table: "TipoTransaccion",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransaccionPago_IdMetodoPago",
                table: "TransaccionPago",
                column: "IdMetodoPago");

            migrationBuilder.CreateIndex(
                name: "IX_TransaccionPago_IdProveedorPago",
                table: "TransaccionPago",
                column: "IdProveedorPago");

            migrationBuilder.CreateIndex(
                name: "IX_TransaccionPago_IdReserva",
                table: "TransaccionPago",
                column: "IdReserva");

            migrationBuilder.CreateIndex(
                name: "IX_Ubicacion_IdBarrio",
                table: "Ubicacion",
                column: "IdBarrio");

            migrationBuilder.CreateIndex(
                name: "IX_Ubicacion_IdCalle",
                table: "Ubicacion",
                column: "IdCalle");

            migrationBuilder.CreateIndex(
                name: "IX_Ubicacion_IdTipoUbicacion",
                table: "Ubicacion",
                column: "IdTipoUbicacion");

            migrationBuilder.CreateIndex(
                name: "IX_Universidad_DominioCorreo",
                table: "Universidad",
                column: "DominioCorreo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_IdPersona",
                table: "Usuario",
                column: "IdPersona");

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioRol_IdRol",
                table: "UsuarioRol",
                column: "IdRol");

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioRol_IdUsuario",
                table: "UsuarioRol",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioTipo_IdTipoUsuario",
                table: "UsuarioTipo",
                column: "IdTipoUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioTipo_IdUsuario",
                table: "UsuarioTipo",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_VacacionLicencia_IdTipoAusencia",
                table: "VacacionLicencia",
                column: "IdTipoAusencia");

            migrationBuilder.CreateIndex(
                name: "IX_VacacionLicencia_IdUsuario",
                table: "VacacionLicencia",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_Vehiculo_IdEmpresa",
                table: "Vehiculo",
                column: "IdEmpresa");

            migrationBuilder.CreateIndex(
                name: "IX_Vehiculo_IdModelo",
                table: "Vehiculo",
                column: "IdModelo");

            migrationBuilder.CreateIndex(
                name: "IX_Vehiculo_IdTipoVehiculo",
                table: "Vehiculo",
                column: "IdTipoVehiculo");

            migrationBuilder.CreateIndex(
                name: "IX_Viaje_IdCondicionClimatica",
                table: "Viaje",
                column: "IdCondicionClimatica");

            migrationBuilder.CreateIndex(
                name: "IX_Viaje_IdConductor",
                table: "Viaje",
                column: "IdConductor");

            migrationBuilder.CreateIndex(
                name: "IX_Viaje_IdHorario",
                table: "Viaje",
                column: "IdHorario");

            migrationBuilder.CreateIndex(
                name: "IX_Viaje_IdRuta",
                table: "Viaje",
                column: "IdRuta");

            migrationBuilder.CreateIndex(
                name: "IX_Viaje_IdTipoViaje",
                table: "Viaje",
                column: "IdTipoViaje");

            migrationBuilder.CreateIndex(
                name: "IX_Viaje_IdVehiculo",
                table: "Viaje",
                column: "IdVehiculo");

            migrationBuilder.CreateIndex(
                name: "IX_ViajeRequisito_IdRequisito",
                table: "ViajeRequisito",
                column: "IdRequisito");

            migrationBuilder.CreateIndex(
                name: "IX_ViajeRequisito_IdViaje",
                table: "ViajeRequisito",
                column: "IdViaje");

            migrationBuilder.CreateIndex(
                name: "IX_ViajeReservadoHistorial_IdUsuario",
                table: "ViajeReservadoHistorial",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_ViajeReservadoHistorial_IdViaje",
                table: "ViajeReservadoHistorial",
                column: "IdViaje");

            migrationBuilder.CreateIndex(
                name: "IX_ZonaGeometria_IdTipoGeometria",
                table: "ZonaGeometria",
                column: "IdTipoGeometria");

            migrationBuilder.CreateIndex(
                name: "IX_ZonaGeometria_NombreZona",
                table: "ZonaGeometria",
                column: "NombreZona",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AlertaSistema");

            migrationBuilder.DropTable(
                name: "AlertaTrafico");

            migrationBuilder.DropTable(
                name: "AsignacionBeneficio");

            migrationBuilder.DropTable(
                name: "AsignacionConductorEntrenamiento");

            migrationBuilder.DropTable(
                name: "AsignacionConductorVehiculo");

            migrationBuilder.DropTable(
                name: "AsignacionDocenteCurso");

            migrationBuilder.DropTable(
                name: "AsignacionEstudianteCarrera");

            migrationBuilder.DropTable(
                name: "Autenticacion");

            migrationBuilder.DropTable(
                name: "CalificacionCriterio");

            migrationBuilder.DropTable(
                name: "CargoAplicado");

            migrationBuilder.DropTable(
                name: "CoberturaZona");

            migrationBuilder.DropTable(
                name: "ContactoPersona");

            migrationBuilder.DropTable(
                name: "CoordenadaZona");

            migrationBuilder.DropTable(
                name: "DescuentoAplicado");

            migrationBuilder.DropTable(
                name: "DesgasteComponente");

            migrationBuilder.DropTable(
                name: "DistanciaRuta");

            migrationBuilder.DropTable(
                name: "DocumentoEmpleado");

            migrationBuilder.DropTable(
                name: "DocumentoVehiculo");

            migrationBuilder.DropTable(
                name: "EvaluacionDesempeno");

            migrationBuilder.DropTable(
                name: "EventoParada");

            migrationBuilder.DropTable(
                name: "FeatureProperty");

            migrationBuilder.DropTable(
                name: "HistorialConsumoCombustible");

            migrationBuilder.DropTable(
                name: "HistorialMantenimientoPreventivo");

            migrationBuilder.DropTable(
                name: "HistorialPrecioTarifa");

            migrationBuilder.DropTable(
                name: "HistorialPuntajePromedio");

            migrationBuilder.DropTable(
                name: "HistorialSalarial");

            migrationBuilder.DropTable(
                name: "HorarioEspecial");

            migrationBuilder.DropTable(
                name: "HorarioExcepcion");

            migrationBuilder.DropTable(
                name: "IncidenteViaje");

            migrationBuilder.DropTable(
                name: "InventarioRepuesto");

            migrationBuilder.DropTable(
                name: "LayerFeature");

            migrationBuilder.DropTable(
                name: "LogGPSViaje");

            migrationBuilder.DropTable(
                name: "LogInspeccion");

            migrationBuilder.DropTable(
                name: "LogModeracionResena");

            migrationBuilder.DropTable(
                name: "ManifiestoViaje");

            migrationBuilder.DropTable(
                name: "MetodoPagoUsuario");

            migrationBuilder.DropTable(
                name: "OrdenTarea");

            migrationBuilder.DropTable(
                name: "ParadaPuntoInteres");

            migrationBuilder.DropTable(
                name: "Perfil");

            migrationBuilder.DropTable(
                name: "Reembolso");

            migrationBuilder.DropTable(
                name: "RegistroAccidente");

            migrationBuilder.DropTable(
                name: "RegistroAsistencia");

            migrationBuilder.DropTable(
                name: "RegistroFinanciero");

            migrationBuilder.DropTable(
                name: "RepuestoCategoria");

            migrationBuilder.DropTable(
                name: "RepuestoOrden");

            migrationBuilder.DropTable(
                name: "ReservaHistorialEstado");

            migrationBuilder.DropTable(
                name: "RespuestaEncuesta");

            migrationBuilder.DropTable(
                name: "RespuestaResena");

            migrationBuilder.DropTable(
                name: "RestriccionRuta");

            migrationBuilder.DropTable(
                name: "RolPermiso");

            migrationBuilder.DropTable(
                name: "RutaCategoria");

            migrationBuilder.DropTable(
                name: "RutaParada");

            migrationBuilder.DropTable(
                name: "SeguimientoPasajero");

            migrationBuilder.DropTable(
                name: "SesionUsuario");

            migrationBuilder.DropTable(
                name: "SuscripcionRuta");

            migrationBuilder.DropTable(
                name: "Ubicacion");

            migrationBuilder.DropTable(
                name: "UsuarioRol");

            migrationBuilder.DropTable(
                name: "UsuarioTipo");

            migrationBuilder.DropTable(
                name: "VacacionLicencia");

            migrationBuilder.DropTable(
                name: "ViajeRequisito");

            migrationBuilder.DropTable(
                name: "ViajeReservadoHistorial");

            migrationBuilder.DropTable(
                name: "ZonaGeometria");

            migrationBuilder.DropTable(
                name: "EventoTrafico");

            migrationBuilder.DropTable(
                name: "Beneficio");

            migrationBuilder.DropTable(
                name: "EntrenamientoConductor");

            migrationBuilder.DropTable(
                name: "Curso");

            migrationBuilder.DropTable(
                name: "Docente");

            migrationBuilder.DropTable(
                name: "Estudiante");

            migrationBuilder.DropTable(
                name: "CriterioCalificacion");

            migrationBuilder.DropTable(
                name: "CargoAdicional");

            migrationBuilder.DropTable(
                name: "TipoContacto");

            migrationBuilder.DropTable(
                name: "ZonaGeografica");

            migrationBuilder.DropTable(
                name: "Descuento");

            migrationBuilder.DropTable(
                name: "TipoDocumentoRH");

            migrationBuilder.DropTable(
                name: "ParadaRealizadaViaje");

            migrationBuilder.DropTable(
                name: "TipoCombustible");

            migrationBuilder.DropTable(
                name: "Tarifa");

            migrationBuilder.DropTable(
                name: "Contrato");

            migrationBuilder.DropTable(
                name: "TipoIncidente");

            migrationBuilder.DropTable(
                name: "GeoFeature");

            migrationBuilder.DropTable(
                name: "MapLayer");

            migrationBuilder.DropTable(
                name: "TipoInspeccion");

            migrationBuilder.DropTable(
                name: "TareaMantenimiento");

            migrationBuilder.DropTable(
                name: "PuntoInteres");

            migrationBuilder.DropTable(
                name: "CuentaContable");

            migrationBuilder.DropTable(
                name: "TipoTransaccion");

            migrationBuilder.DropTable(
                name: "TransaccionPago");

            migrationBuilder.DropTable(
                name: "CategoriaRepuesto");

            migrationBuilder.DropTable(
                name: "OrdenMantenimiento");

            migrationBuilder.DropTable(
                name: "Repuesto");

            migrationBuilder.DropTable(
                name: "PreguntaEncuesta");

            migrationBuilder.DropTable(
                name: "Resena");

            migrationBuilder.DropTable(
                name: "Permiso");

            migrationBuilder.DropTable(
                name: "CategoriaRuta");

            migrationBuilder.DropTable(
                name: "PasajeroViaje");

            migrationBuilder.DropTable(
                name: "Calle");

            migrationBuilder.DropTable(
                name: "TipoUbicacion");

            migrationBuilder.DropTable(
                name: "Rol");

            migrationBuilder.DropTable(
                name: "TipoUsuario");

            migrationBuilder.DropTable(
                name: "TipoAusencia");

            migrationBuilder.DropTable(
                name: "RequisitoViaje");

            migrationBuilder.DropTable(
                name: "Carrera");

            migrationBuilder.DropTable(
                name: "TipoDescuento");

            migrationBuilder.DropTable(
                name: "DepartamentoRH");

            migrationBuilder.DropTable(
                name: "EstadoContrato");

            migrationBuilder.DropTable(
                name: "TipoContrato");

            migrationBuilder.DropTable(
                name: "TipoGeometria");

            migrationBuilder.DropTable(
                name: "MetodoPago");

            migrationBuilder.DropTable(
                name: "ProveedorPago");

            migrationBuilder.DropTable(
                name: "Reserva");

            migrationBuilder.DropTable(
                name: "ProveedorMantenimiento");

            migrationBuilder.DropTable(
                name: "TipoMantenimiento");

            migrationBuilder.DropTable(
                name: "Encuesta");

            migrationBuilder.DropTable(
                name: "TipoResena");

            migrationBuilder.DropTable(
                name: "Parada");

            migrationBuilder.DropTable(
                name: "TipoPasajero");

            migrationBuilder.DropTable(
                name: "Barrio");

            migrationBuilder.DropTable(
                name: "Facultad");

            migrationBuilder.DropTable(
                name: "AsientoViaje");

            migrationBuilder.DropTable(
                name: "PoliticaCancelacion");

            migrationBuilder.DropTable(
                name: "TipoEncuesta");

            migrationBuilder.DropTable(
                name: "TipoParada");

            migrationBuilder.DropTable(
                name: "Campus");

            migrationBuilder.DropTable(
                name: "Viaje");

            migrationBuilder.DropTable(
                name: "TipoCampus");

            migrationBuilder.DropTable(
                name: "Universidad");

            migrationBuilder.DropTable(
                name: "CondicionClimatica");

            migrationBuilder.DropTable(
                name: "Conductor");

            migrationBuilder.DropTable(
                name: "HorarioRecurrente");

            migrationBuilder.DropTable(
                name: "TipoViaje");

            migrationBuilder.DropTable(
                name: "Vehiculo");

            migrationBuilder.DropTable(
                name: "Usuario");

            migrationBuilder.DropTable(
                name: "Ruta");

            migrationBuilder.DropTable(
                name: "EmpresaTransporte");

            migrationBuilder.DropTable(
                name: "ModeloVehiculo");

            migrationBuilder.DropTable(
                name: "TipoVehiculo");

            migrationBuilder.DropTable(
                name: "PersonaSEGIP");

            migrationBuilder.DropTable(
                name: "ZonaTarifaria");

            migrationBuilder.DropTable(
                name: "FabricanteVehiculo");

            migrationBuilder.DropTable(
                name: "Municipio");

            migrationBuilder.DropTable(
                name: "TipoIdentificacion");

            migrationBuilder.DropTable(
                name: "Provincia");

            migrationBuilder.DropTable(
                name: "Ciudad");

            migrationBuilder.DropTable(
                name: "Pais");
        }
    }
}
