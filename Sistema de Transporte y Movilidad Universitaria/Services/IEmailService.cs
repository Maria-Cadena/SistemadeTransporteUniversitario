
using System.Threading.Tasks;
namespace Sistema_de_Transporte_y_Movilidad_Universitaria.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string message);
    }
}
