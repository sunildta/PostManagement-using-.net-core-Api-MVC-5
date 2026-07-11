using System.Web;
using PostManagement.MVC.Models;

namespace PostManagement.MVC.Services
{
    public static class SessionTokenStore
    {
        private const string SessionKey = "PostManagement.UserSession";

        public static UserSession Current
        {
            get { return HttpContext.Current.Session[SessionKey] as UserSession; }
        }

        public static bool IsAuthenticated
        {
            get { return Current != null && !Current.IsExpired; }
        }

        public static void Save(AuthResult authResult)
        {
            HttpContext.Current.Session[SessionKey] = UserSession.FromAuthResult(authResult);
        }

        public static void Save(UserSession session)
        {
            HttpContext.Current.Session[SessionKey] = session;
        }

        public static void Clear()
        {
            HttpContext.Current.Session.Remove(SessionKey);
        }
    }
}
