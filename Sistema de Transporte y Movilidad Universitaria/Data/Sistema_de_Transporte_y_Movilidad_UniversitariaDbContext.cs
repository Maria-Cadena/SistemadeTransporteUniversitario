using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Sistema_de_Transporte_y_Movilidad_Universitaria.Models;

namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Data
{
    public class Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext : DbContext
    {
        public Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext (DbContextOptions<Sistema_de_Transporte_y_Movilidad_UniversitariaDbContext> options)
            : base(options)
        {
        }

        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Pais> Pais { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Ciudad> Ciudad { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Provincia> Provincia { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Municipio> Municipio { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Barrio> Barrio { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Calle> Calle { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.TipoUbicacion> TipoUbicacion { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.ZonaGeografica> ZonaGeografica { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.CoberturaZona> CoberturaZona { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Ubicacion> Ubicacion { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.TipoIdentificacion> TipoIdentificacion { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.PersonaSEGIP> PersonaSEGIP { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.TipoContacto> TipoContacto { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.ContactoPersona> ContactoPersona { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.TipoCampus> TipoCampus { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Universidad> Universidad { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Campus> Campus { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Facultad> Facultad { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.TipoUsuario> TipoUsuario { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Rol> Rol { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Permiso> Permiso { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.RolPermiso> RolPermiso { get; set; } = default!; public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Carrera> Carrera { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Curso> Curso { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Usuario> Usuario { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Autenticacion> Autenticacion { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Perfil> Perfil { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.SesionUsuario> SesionUsuario { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.UsuarioTipo> UsuarioTipo { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.UsuarioRol> UsuarioRol { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.PasswordResetToken> PasswordResetTokens { get; set; }
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Estudiante> Estudiante { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Docente> Docente { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.AsignacionDocenteCurso> AsignacionDocenteCurso { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.AsignacionEstudianteCarrera> AsignacionEstudianteCarrera { get; set; } = default!;
        
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.PuntoInteres> PuntoInteres { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.TipoParada> TipoParada { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Parada> Parada { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.ParadaPuntoInteres> ParadaPuntoInteres { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.ZonaTarifaria> ZonaTarifaria { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Ruta> Ruta { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.RutaParada> RutaParada { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.HorarioRecurrente> HorarioRecurrente { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.HorarioEspecial> HorarioEspecial { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.CondicionClimatica> CondicionClimatica { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.RestriccionRuta> RestriccionRuta { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.EventoTrafico> EventoTrafico { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.AlertaTrafico> AlertaTrafico { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.DistanciaRuta> DistanciaRuta { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.TipoViaje> TipoViaje { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.CategoriaRuta> CategoriaRuta { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.RutaCategoria> RutaCategoria { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.HorarioExcepcion> HorarioExcepcion { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.TipoVehiculo> TipoVehiculo { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.FabricanteVehiculo> FabricanteVehiculo { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.ModeloVehiculo> ModeloVehiculo { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Vehiculo> Vehiculo { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.EmpresaTransporte> EmpresaTransporte { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Conductor> Conductor { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.TipoMantenimiento> TipoMantenimiento { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.ProveedorMantenimiento> ProveedorMantenimiento { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Repuesto> Repuesto { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.CategoriaRepuesto> CategoriaRepuesto { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.RepuestoCategoria> RepuestoCategoria { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.InventarioRepuesto> InventarioRepuesto { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.OrdenMantenimiento> OrdenMantenimiento { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.RepuestoOrden> RepuestoOrden { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.TipoCombustible> TipoCombustible { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.HistorialConsumoCombustible> HistorialConsumoCombustible { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.TipoInspeccion> TipoInspeccion { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.LogInspeccion> LogInspeccion { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.TareaMantenimiento> TareaMantenimiento { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.HistorialMantenimientoPreventivo> HistorialMantenimientoPreventivo { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.OrdenTarea> OrdenTarea { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.DesgasteComponente> DesgasteComponente { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.DocumentoVehiculo> DocumentoVehiculo { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.RegistroAccidente> RegistroAccidente { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.EntrenamientoConductor> EntrenamientoConductor { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.AsignacionConductorEntrenamiento> AsignacionConductorEntrenamiento { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Viaje> Viaje { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.LogGPSViaje> LogGPSViaje { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.ParadaRealizadaViaje> ParadaRealizadaViaje { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.TipoIncidente> TipoIncidente { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.IncidenteViaje> IncidenteViaje { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.AlertaSistema> AlertaSistema { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.AsientoViaje> AsientoViaje { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.SuscripcionRuta> SuscripcionRuta { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.ViajeReservadoHistorial> ViajeReservadoHistorial { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.TipoPasajero> TipoPasajero { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.PasajeroViaje> PasajeroViaje { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.ManifiestoViaje> ManifiestoViaje { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.EventoParada> EventoParada { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.SeguimientoPasajero> SeguimientoPasajero { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.RequisitoViaje> RequisitoViaje { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.ViajeRequisito> ViajeRequisito { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.MetodoPago> MetodoPago { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.ProveedorPago> ProveedorPago { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.TipoTransaccion> TipoTransaccion { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.CuentaContable> CuentaContable { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.TipoDescuento> TipoDescuento { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.PoliticaCancelacion> PoliticaCancelacion { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Reserva> Reserva { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.TransaccionPago> TransaccionPago { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.CargoAdicional> CargoAdicional { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.CargoAplicado> CargoAplicado { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Reembolso> Reembolso { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Descuento> Descuento { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.DescuentoAplicado> DescuentoAplicado { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.ReservaHistorialEstado> ReservaHistorialEstado { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.MetodoPagoUsuario> MetodoPagoUsuario { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.RegistroFinanciero> RegistroFinanciero { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.TipoResena> TipoResena { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Resena> Resena { get; set; } = default!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Universidad>()
                .HasIndex(u => u.DominioCorreo)
                .IsUnique();

            base.OnModelCreating(modelBuilder);
            // Configuración para PuntoInteres
            modelBuilder.Entity<PuntoInteres>(entity =>
            {
                // La latitud y longitud requieren alta precisión. Por ejemplo, (18, 10)
                // significa 18 dígitos en total, con 10 después del punto decimal.
                entity.Property(p => p.Latitud).HasPrecision(18, 10);
                entity.Property(p => p.Longitud).HasPrecision(18, 10);
            });

            // Configuración para Ubicacion
            modelBuilder.Entity<Ubicacion>(entity =>
            {
                entity.Property(u => u.Latitud).HasPrecision(18, 10);
                entity.Property(u => u.Longitud).HasPrecision(18, 10);
            });

            base.OnModelCreating(modelBuilder);

            // 1. Configuración para 'DistanciaRuta'
            modelBuilder.Entity<DistanciaRuta>()
                .Property(d => d.DistanciaKm)
                .HasPrecision(18, 2); // 18 dígitos en total, 2 después de la coma. Ajusta si necesitas más.

            // 2. Configuración para 'EventoTrafico'
            modelBuilder.Entity<EventoTrafico>()
                .Property(e => e.Latitud)
                .HasPrecision(18, 10); // Alta precisión para coordenadas.
            modelBuilder.Entity<EventoTrafico>()
                .Property(e => e.Longitud)
                .HasPrecision(18, 10);
            modelBuilder.Entity<Parada>()
                .Property(p => p.Latitud)
                .HasPrecision(18, 10);
            modelBuilder.Entity<Parada>()
                .Property(p => p.Longitud)
                .HasPrecision(18, 10);
            modelBuilder.Entity<OrdenMantenimiento>()
                .Property(o => o.Costo)
                .HasPrecision(18, 2);
            modelBuilder.Entity<PasajeroViaje>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasOne(e => e.Usuario)
                      .WithMany()
                      .HasForeignKey(e => e.IdUsuario)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Viaje)
                      .WithMany()
                      .HasForeignKey(e => e.IdViaje)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.ParadaAbordaje)
                      .WithMany()
                      .HasForeignKey(e => e.IdParadaAbordaje)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.PuntoDescenso)
                      .WithMany()
                      .HasForeignKey(e => e.IdPuntoDescenso)
                      .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<TipoTransaccion>()
                .HasIndex(t => t.Nombre)
                .IsUnique();

            modelBuilder.Entity<CuentaContable>()
            .HasIndex(c => c.Nombre)
            .IsUnique();
            modelBuilder.Entity<TipoDescuento>()
                .HasIndex(t => t.Nombre)
                .IsUnique();
            modelBuilder.Entity<PoliticaCancelacion>()
                .HasIndex(p => p.Nombre)
                .IsUnique();
            // Configure the precision for the 'MontoTotal' property
            modelBuilder.Entity<Reserva>()
                .Property(r => r.MontoTotal)
                .HasPrecision(18, 2);

            // Configure the precision for the 'MontoTransaccion' property
            modelBuilder.Entity<TransaccionPago>()
                .Property(t => t.MontoTransaccion)
                .HasPrecision(18, 2);
            modelBuilder.Entity<CargoAdicional>()
                .HasIndex(c => c.Nombre)
                .IsUnique();
            modelBuilder.Entity<TipoResena>()
                .HasIndex(t => t.Nombre)
                .IsUnique();
            modelBuilder.Entity<CriterioCalificacion>()
                .HasIndex(c => c.Nombre)
                .IsUnique();
            modelBuilder.Entity<RespuestaResena>()
                .HasOne(r => r.Usuario)
                .WithMany()
                .HasForeignKey(r => r.IdUsuarioStaff)
                .OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<LogModeracionResena>()
                .HasOne(l => l.Usuario) 
                .WithMany() 
                .HasForeignKey(l => l.IdUsuarioModerador)
                .OnDelete(DeleteBehavior.NoAction); 
            modelBuilder.Entity<LogModeracionResena>()
                .HasOne(l => l.Resena)
                .WithMany()
                .HasForeignKey(l => l.IdResena)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<TipoEncuesta>()
                 .HasIndex(e => e.Nombre)
                    .IsUnique();
            modelBuilder.Entity<DepartamentoRH>()
                .HasIndex(d => d.Nombre)
                .IsUnique();
            modelBuilder.Entity<Contrato>()
                .HasIndex(c => c.IdUsuario)
                .IsUnique();
            modelBuilder.Entity<TipoDocumentoRH>()
                .HasIndex(t => t.Nombre)
                .IsUnique();
            modelBuilder.Entity<Beneficio>()
               .HasIndex(b => b.Nombre)
               .IsUnique();

            modelBuilder.Entity<TipoAusencia>()
                .HasIndex(a => a.Nombre)
                .IsUnique();
            modelBuilder.Entity<MapLayer>()
                .HasIndex(l => l.NombreCapa)
                .IsUnique();

            modelBuilder.Entity<TipoGeometria>()
                .HasIndex(t => t.NombreTipo)
                .IsUnique();

            modelBuilder.Entity<ZonaGeometria>()
                .HasIndex(z => z.NombreZona)
                .IsUnique();

            modelBuilder.Entity<LayerFeature>()
                .HasKey(lf => new { lf.IdLayer, lf.IdFeature });
            modelBuilder.Entity<Tarifa>()
                .HasIndex(t => t.Nombre)
                .IsUnique();
            modelBuilder.Entity<Tarifa>(entity =>
            {

                entity.Property(e => e.Monto)
                      .HasPrecision(18, 2);
            });
            modelBuilder.Entity<HistorialPrecioTarifa>(entity =>
            {

                entity.Property(e => e.MontoAnterior)
                      .HasPrecision(18, 2); 

                entity.Property(e => e.MontoNuevo)
                      .HasPrecision(18, 2);
            });

            modelBuilder.Entity<AsignacionConductorVehiculo>()
        .HasOne(acv => acv.Conductor)
        .WithMany()
        .HasForeignKey(acv => acv.IdConductor)
        .OnDelete(DeleteBehavior.Cascade); // Assuming this is the desired behavior

            modelBuilder.Entity<AsignacionConductorVehiculo>()
                .HasOne(acv => acv.Vehiculo)
                .WithMany()
                .HasForeignKey(acv => acv.IdVehiculo)
                .OnDelete(DeleteBehavior.Cascade); // Assuming this is the desired behavior

            // This is the key change to fix the error:
            modelBuilder.Entity<AsignacionConductorVehiculo>()
                .HasOne(acv => acv.Viaje)
                .WithMany() // Or specify the navigation property on the Viaje model
                .HasForeignKey(acv => acv.IdViaje)
                .OnDelete(DeleteBehavior.Restrict); // Prevents cascading delete for this relationship

            // Call the base method to ensure default configurations are applied
            base.OnModelCreating(modelBuilder);
        }
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.RespuestaResena> RespuestaResena { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.CriterioCalificacion> CriterioCalificacion { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.CalificacionCriterio> CalificacionCriterio { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.HistorialPuntajePromedio> HistorialPuntajePromedio { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.LogModeracionResena> LogModeracionResena { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.TipoEncuesta> TipoEncuesta { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Encuesta> Encuesta { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.PreguntaEncuesta> PreguntaEncuesta { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.RespuestaEncuesta> RespuestaEncuesta { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.TipoContrato> TipoContrato { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.EstadoContrato> EstadoContrato { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.DepartamentoRH> DepartamentoRH { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Contrato> Contrato { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.HistorialSalarial> HistorialSalarial { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.TipoDocumentoRH> TipoDocumentoRH { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Beneficio> Beneficio { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.AsignacionBeneficio> AsignacionBeneficio { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.RegistroAsistencia> RegistroAsistencia { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.TipoAusencia> TipoAusencia { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.VacacionLicencia> VacacionLicencia { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.EvaluacionDesempeno> EvaluacionDesempeno { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.DocumentoEmpleado> DocumentoEmpleado { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.MapLayer> MapLayer { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.TipoGeometria> TipoGeometria { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.GeoFeature> GeoFeature { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.FeatureProperty> FeatureProperty { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.LayerFeature> LayerFeature { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.ZonaGeometria> ZonaGeometria { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.CoordenadaZona> CoordenadaZona { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.Tarifa> Tarifa { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.HistorialPrecioTarifa> HistorialPrecioTarifa { get; set; } = default!;
        public DbSet<Sistema_de_Transporte_y_Movilidad_Universitaria.Models.AsignacionConductorVehiculo> AsignacionConductorVehiculo { get; set; } = default!;
    }

}
