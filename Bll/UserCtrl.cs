using QLphongkham.Model;

namespace QLphongkham.Control
{
    internal class UserCtrl
    {
        private UserMod mod = new UserMod();

        public string Authenticate(string username, string password)
        {
            return mod.Authenticate(username, password);
        }
    }
}
