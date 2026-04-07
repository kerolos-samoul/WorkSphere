using Demo.DAL.Models;

namespace Demo.PL.Helper
{
    public interface IMailService
    {
        public void SendMail(Email email);
    }
}
