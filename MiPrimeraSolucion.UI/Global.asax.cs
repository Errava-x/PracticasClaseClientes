using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace MiPrimeraSolucion.UI
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        protected void Application_Error()
        {
            Exception exception = Server.GetLastError();
			// Aquí puedes registrar el error en un archivo de log o base de datos
			// Por ejemplo: LogError(exception);
			//Interfaz de manejo de error en base de datos
			//guardarEnBaseDatos.Error(exception);
            Response.Clear();
            Server.ClearError();
            // Redirige a la acción Index del ErrorController. La vista Error está en Views/Shared/Error.cshtml
            Response.Redirect("~/Error");   
        }       
    }
}
